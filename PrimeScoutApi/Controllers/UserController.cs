using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeScoutApi.Models.Dtos;
using PrimeScoutApi.Services;
using PrimeScoutAPIs.Data;
using PrimeScoutAPIs.Models;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;

namespace PrimeScoutApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly PrimeScoutContext _context;
        private readonly JwtTokenService _jwtService;
        private readonly NotificationService _notificationService;

        public UserController(PrimeScoutContext context, JwtTokenService jwtService, NotificationService notificationService)
        {
            _context = context;
            _jwtService = jwtService;
            _notificationService = notificationService;
        }

        private static readonly string[] ValidRoles = { "Athlete", "Coach", "Parent", "Scout", "LeagueAdmin" };

        [HttpPost("register")]
        public async Task<ActionResult> Register(AddUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email and password are required.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Name is required.");

            if (string.IsNullOrWhiteSpace(dto.Role) || !ValidRoles.Contains(dto.Role))
                return BadRequest("Invalid role specified.");

            bool exists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
            if (exists)
                return BadRequest("A user with this email already exists.");

            int? age = null;
            bool isMinor = false;
            Parent? linkedParent = null;

            if (dto.Role.ToLower() == "athlete")
            {
                if (dto.DateOfBirth is null)
                    return BadRequest("Date of birth is required for an Athlete.");

                age = CalculateAge(dto.DateOfBirth.Value);
                isMinor = age < 18;

                if (isMinor)
                {
                    if (string.IsNullOrWhiteSpace(dto.ParentEmail))
                        return BadRequest("Athletes under 18 must provide a parent's email address.");

                    var parentUser = await _context.Users
                        .FirstOrDefaultAsync(u => u.Email == dto.ParentEmail && u.Role == "Parent");

                    if (parentUser is null)
                        return BadRequest("No parent account was found with that email. Your parent needs to create a PrimeScout account first, then you can sign up.");

                    linkedParent = await _context.Parents.FirstOrDefaultAsync(p => p.UserId == parentUser.UserId);
                    if (linkedParent is null)
                        return BadRequest("Could not find a matching parent profile. Please contact support.");
                }
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = new User
                {
                    Email = dto.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Role = dto.Role,
                    Status = "Active",
                    LastLogin = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync(); // populates user.UserId

                switch (dto.Role)
                {
                    case "Athlete":
                        var athlete = new Athlete
                        {
                            UserId = user.UserId,
                            Name = dto.Name,
                            DateOfBirth = dto.DateOfBirth,
                            Verified = false,
                            ParentId = null, // only set once the parent approves, not at signup
                            Sport = "Soccer",
                            AccountLocked = isMinor // locked until parent consent, if under 18
                        };
                        _context.Athletes.Add(athlete);

                        if (isMinor)
                        {
                            await _context.SaveChangesAsync(); // need athlete.AthleteId before creating the link request

                            var linkRequest = new ParentLinkRequest
                            {
                                AthleteId = athlete.AthleteId,
                                ParentId = linkedParent!.ParentId,
                                Status = "Pending",
                                DateRequested = DateTime.UtcNow
                            };
                            _context.ParentLinkRequests.Add(linkRequest);
                            await _context.SaveChangesAsync();
                            await transaction.CommitAsync();

                            await _notificationService.CreateAsync(
                                linkedParent.UserId!.Value,
                                "New Account Consent Request",
                                $"{dto.Name} wants to join PrimeScout and needs your consent.",
                                "SignupConsent",
                                linkRequest.RequestId);

                            // No token issued — the account stays locked until the parent approves.
                            return Ok(new
                            {
                                status = "PendingParentConsent",
                                message = "Your account has been created and is waiting for your parent's approval. You'll be able to log in once they approve it."
                            });
                        }
                        break;

                    case "Coach":
                        _context.Coaches.Add(new Coach
                        {
                            UserId = user.UserId,
                            Name = dto.Name
                        });
                        break;

                    case "Parent":
                        _context.Parents.Add(new Parent
                        {
                            UserId = user.UserId,
                            Name = dto.Name,
                            ConsentStatus = false
                        });
                        break;

                    case "Scout":
                        _context.Scouts.Add(new Scout
                        {
                            UserId = user.UserId,
                            Name = dto.Name
                        });
                        break;

                    case "LeagueAdmin":
                        _context.LeagueAdmins.Add(new LeagueAdmin
                        {
                            UserId = user.UserId,
                            Name = dto.Name
                        });
                        break;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var token = _jwtService.GenerateToken(user);
                return Ok(new AuthDto
                {
                    UserId = user.UserId,
                    Email = user.Email,
                    Role = user.Role,
                    Token = token
                });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private static int CalculateAge(DateOnly dateOfBirth)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - dateOfBirth.Year;
            if (dateOfBirth > today.AddYears(-age))
                age--;
            return age;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthDto>> Login(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email and password are required.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                return Unauthorized("Invalid email or password.");

            if (user.Role == "Athlete")
            {
                var athlete = await _context.Athletes.FirstOrDefaultAsync(a => a.UserId == user.UserId);
                if (athlete is not null && athlete.AccountLocked)
                {
                    return StatusCode(403, "Your account is awaiting your parent's approval. Please ask them to approve it in the PrimeScout app before you can log in.");
                }
            }

            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user);
            return Ok(new AuthDto
            {
                UserId = user.UserId,
                Email = user.Email,
                Role = user.Role,
                Token = token
            });
        }

        private async Task<string?> GetNameForUserAsync(int userId, string? role)
        {
            return role switch
            {
                "Athlete" => (await _context.Athletes.FirstOrDefaultAsync(a => a.UserId == userId))?.Name,
                "Coach" => (await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == userId))?.Name,
                "Parent" => (await _context.Parents.FirstOrDefaultAsync(p => p.UserId == userId))?.Name,
                _ => null
            };
        }

        //====================================================
        // GET: api/User
        //====================================================
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<GetUserDto>>> GetUsers()
        {
            var users = await _context.Users.ToListAsync();
            var result = new List<GetUserDto>();
            foreach (var u in users)
            {
                result.Add(new GetUserDto
                {
                    UserId = u.UserId,
                    Email = u.Email,
                    Role = u.Role,
                    Status = u.Status,
                    LastLogin = u.LastLogin,
                    Name = await GetNameForUserAsync(u.UserId, u.Role)
                });
            }
            return Ok(result);
        }

        //====================================================
        // GET: api/User/{id}
        //====================================================
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<GetUserDto>> GetUserId(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            if (user is null)
                return NotFound();
            return Ok(new GetUserDto
            {
                UserId = user.UserId,
                Email = user.Email,
                Role = user.Role,
                Status = user.Status,
                LastLogin = user.LastLogin,
                Name = await GetNameForUserAsync(user.UserId, user.Role)
            });
        }

        //====================================================
        // GET: api/User/me
        //====================================================
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<GetUserDto>> GetUser()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user is null)
                return NotFound();
            return Ok(new GetUserDto
            {
                UserId = user.UserId,
                Email = user.Email,
                Role = user.Role,
                Status = user.Status,
                LastLogin = user.LastLogin,
                Name = await GetNameForUserAsync(user.UserId, user.Role)
            });
        }

        [Authorize]
        [HttpPut("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user is null)
                return NotFound();
            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.Password))
                return Unauthorized("Current password is incorrect.");
            if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 6)
                return BadRequest("New password must be at least 6 characters.");
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // POST: api/User/follow/{userId}
        //====================================================
        [Authorize]
        [HttpPost("follow/{userId}")]
        public async Task<IActionResult> Follow(int userId)
        {
            var myIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (myIdClaim is null || !int.TryParse(myIdClaim, out var myId))
                return Unauthorized();
            if (myId == userId)
                return BadRequest("You cannot follow yourself.");
            bool targetExists = await _context.Users.AnyAsync(u => u.UserId == userId);
            if (!targetExists)
                return NotFound("User not found.");
            bool alreadyFollowing = await _context.UserConnections
                .AnyAsync(c => c.FollowerUserId == myId && c.FollowingUserId == userId);
            if (alreadyFollowing)
                return BadRequest("Already following this user.");
            _context.UserConnections.Add(new UserConnection
            {
                FollowerUserId = myId,
                FollowingUserId = userId,
                CreatedDate = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return Ok();
        }

        //====================================================
        // DELETE: api/User/follow/{userId}
        //====================================================
        [Authorize]
        [HttpDelete("Unfollow/{userId}")]
        public async Task<IActionResult> Unfollow(int userId)
        {
            var myIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (myIdClaim is null || !int.TryParse(myIdClaim, out var myId))
                return Unauthorized();
            var connection = await _context.UserConnections
                .FirstOrDefaultAsync(c => c.FollowerUserId == myId && c.FollowingUserId == userId);
            if (connection is null)
                return NotFound("You are not following this user.");
            _context.UserConnections.Remove(connection);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //====================================================
        // GET: api/User/following
        // Returns just the list of UserIds I follow, for the frontend to join against.
        //====================================================
        [Authorize]
        [HttpGet("Getfollowing")]
        public async Task<ActionResult<List<int>>> GetFollowing()
        {
            var myIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (myIdClaim is null || !int.TryParse(myIdClaim, out var myId))
                return Unauthorized();
            var followingIds = await _context.UserConnections
                .Where(c => c.FollowerUserId == myId)
                .Select(c => c.FollowingUserId)
                .ToListAsync();
            return Ok(followingIds);
        }
    }
}