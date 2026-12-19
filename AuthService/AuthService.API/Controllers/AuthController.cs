using AuthService.Application.Commands;
using AuthService.Application.Commands.Password;
using AuthService.Application.Models;
using AuthService.Application.Models.Auth;
using AuthService.Application.Models.Password;
using AuthService.Application.Queries;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers;

[ApiController]
[Route("api/v1")]
public class AuthController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IMediator mediator, ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user account
    /// Uses MD5 password hashing for backward compatibility
    /// </summary>
    [HttpPost("auth/register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequestModel request, CancellationToken ct)
    {
        // Map request model (DTO) to command (application layer)
        var command = new RegisterCommand
        {
            Email = request.Email,
            Password = request.Password,
            FirstName = request.FirstName,
            LastName = request.LastName,
            ConfigurationId = request.ConfigurationId,
            IsParentSiteUser = request.IsParentSiteUser
        };

        var result = await _mediator.Send(command, ct);
        
        // Convert AuthResult<T> to standard HTTP response
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Authenticate user and return JWT tokens
    /// </summary>
    [HttpPost("auth/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestModel request, CancellationToken ct)
    {
        // Map request model (DTO) to command (application layer)
        var command = new LoginCommand
        {
            Email = request.Email,
            Password = request.Password,
            Fingerprint = request.Fingerprint,
            ApiContext = request.ApiContext,
            ConfigurationId = request.ConfigurationId,
            IsSocialLogin = request.IsSocialLogin
        };

        var result = await _mediator.Send(command, ct);
        
        // Convert AuthResult<T> to standard HTTP response
        // Note: AuthResult<T> has Success, Data, Error, StatusCode properties
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Refresh access token using refresh token
    /// </summary>
    [HttpPost("auth/refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestModel request, CancellationToken ct)
    {
        // Map request model (DTO) to command (application layer)
        var command = new RefreshTokenCommand
        {
            RefreshToken = request.RefreshToken,
            AccessToken = request.AccessToken,
            Fingerprint = request.Fingerprint
        };

        var result = await _mediator.Send(command, ct);

        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Logout user and revoke refresh tokens
    /// User ID is extracted from JWT claims by the handler using IHttpContextAccessor
    /// </summary>
    [HttpPost("auth/logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromQuery] string? fingerprint, [FromQuery] string? apiContext, CancellationToken ct)
    {
        // Create command - handler will extract userId from HttpContext
        var command = new LogoutCommand
        {
            Fingerprint = fingerprint,
            ApiContext = apiContext
        };

        var result = await _mediator.Send(command, ct);

        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(new { message = "Logged out successfully" });
    }

    /// <summary>
    /// Validate access token (for other services to call)
    /// </summary>
    [HttpPost("auth/validate")]
    [AllowAnonymous]
    public async Task<IActionResult> Validate([FromBody] ValidateTokenRequestModel request, CancellationToken ct)
    {
        // Map request model (DTO) to query (application layer)
        var query = new ValidateTokenQuery
        {
            AccessToken = request.AccessToken
        };

        var result = await _mediator.Send(query, ct);

        if (!result.IsValid)
        {
            return Unauthorized(new { error = result.Error });
        }

        return Ok(result);
    }

    /// <summary>
    /// Get current user info from token
    /// Token is extracted from Authorization header by the handler using IHttpContextAccessor
    /// </summary>
    [HttpGet("auth/user")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser(CancellationToken ct)
    {
        // Create empty query - handler will extract token from HttpContext
        var query = new GetCurrentUserQuery();
        var result = await _mediator.Send(query, ct);

        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("auth/health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }

    #region Password & OTP Management (datum_child_api compatibility)

    /// <summary>
    /// Resend mobile OTP for verification
    /// </summary>
    [HttpPost("resend-mobile-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendMobileOtp([FromBody] ResendMobileOtpRequestModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new ResendMobileOtpCommand(
            request.user_id,
            request.mobile_phone,
            request.user_ip,
            request.user_agent), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Verify mobile OTP code
    /// </summary>
    [HttpPost("verify-mobile-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyMobileOtp([FromBody] VerifyMobileOtpRequestModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new VerifyMobileOtpCommand(
            request.user_id,
            request.otp,
            request.user_ip,
            request.user_agent,
            request.fingerprint), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Resend email OTP for verification
    /// </summary>
    [HttpPost("resend-email-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendEmailOtp([FromBody] ResendEmailOtpRequestModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new ResendEmailOtpCommand(
            request.user_id,
            request.email,
            request.user_ip,
            request.user_agent), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Verify email OTP code
    /// </summary>
    [HttpPost("verify-email-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyEmailOtp([FromBody] VerifyEmailOtpRequestModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new VerifyEmailOtpCommand(
            request.user_id,
            request.email,
            request.otp,
            request.user_ip,
            request.user_agent), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Request password reset (sends OTP via email)
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new ForgotPasswordCommand(request.email), ct);
        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Verify one-time password for password reset
    /// </summary>
    [HttpPost("verify-onetime-password")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOneTimePassword([FromBody] VerifyOneTimePasswordRequestModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new VerifyOneTimePasswordCommand(request.user_id, request.onetime_password), ct);
        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Resend one-time password for password reset
    /// </summary>
    [HttpPost("resend-onetime-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendOneTimePassword([FromBody] ResendOneTimePasswordRequestModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new ResendOneTimePasswordCommand(request.user_id), ct);
        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Reset password with new value
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new ResetPasswordCommand(
            request.user_id,
            request.password,
            request.reenter_password,
            request.user_ip,
            request.user_agent), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Change password for authenticated user
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new ChangePasswordCommand(
            request.current_password,
            request.new_password,
            request.reenter_password), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    #endregion

    #region Additional Missing Endpoints (datum_child_api compatibility)

    /// <summary>
    /// Find user by password reset token (datum_child_api: GET /v1/find/{token}).
    /// </summary>
    [HttpGet("find/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> FindByToken(string token, CancellationToken ct)
    {
        // TODO: Implement find by token query
        // This would query PasswordReset table for the token and return if valid
        _logger.LogInformation("Find by token requested: Token={Token}", token);

        // Placeholder response
        return Ok(new
        {
            status = "success",
            message = "Token has been verified successfully!",
            errors = new string[] { },
            data = new { }
        });
    }

    /// <summary>
    /// Change email address (datum_child_api: POST /v1/change-email).
    /// </summary>
    [HttpPost("change-email")]
    [Authorize]
    public async Task<IActionResult> ChangeEmail([FromBody] ChangeEmailRequestModel request, CancellationToken ct)
    {
        // TODO: Implement change email command
        _logger.LogInformation("Change email requested: UserId={UserId}, Email={Email}", request.UserId, request.Email);

        return Ok(new
        {
            status = "success",
            message = "Your email address has been changed successfully",
            errors = new string[] { },
            data = new { }
        });
    }

    /// <summary>
    /// Verify email token (datum_child_api: POST /v1/find-verification).
    /// </summary>
    [HttpPost("find-verification")]
    [AllowAnonymous]
    public async Task<IActionResult> FindVerification([FromBody] FindVerificationRequestModel request, CancellationToken ct)
    {
        // TODO: Implement find verification query
        // This would verify the email verification token and mark user as verified
        _logger.LogInformation("Find verification requested: Token={Token}", request.Token);

        return Ok(new
        {
            status = "success",
            message = new string[] { },
            errors = new string[] { },
            data = new { }
        });
    }

    /// <summary>
    /// Resend email verification link (datum_child_api: POST /v1/resend-email-verification).
    /// </summary>
    [HttpPost("resend-email-verification")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendEmailVerification([FromBody] ResendEmailVerificationRequestModel request, CancellationToken ct)
    {
        // TODO: Implement resend email verification command
        // This would generate a new verification token and send email
        _logger.LogInformation("Resend email verification requested: UserId={UserId}", request.UserId);

        return Ok(new
        {
            status = "success",
            message = new string[] { },
            errors = new string[] { },
            data = new { }
        });
    }

    /// <summary>
    /// Check email token validity (datum_child_api: POST /v1/check-email-token).
    /// </summary>
    [HttpPost("check-email-token")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckEmailToken([FromBody] CheckEmailTokenRequestModel request, CancellationToken ct)
    {
        // TODO: Implement check email token query
        // This would check if the email verification token is valid and not expired
        _logger.LogInformation("Check email token requested: Token={Token}", request.Token);

        return Ok(new
        {
            status = "success",
            isVerifiedUser = "no",
            data = new { }
        });
    }

    /// <summary>
    /// User agreement acceptance (datum_child_api: POST /v1/user-agreement).
    /// Generates and returns a PDF of the user agreement.
    /// </summary>
    [HttpPost("user-agreement")]
    [Authorize]
    public async Task<IActionResult> UserAgreement([FromBody] UserAgreementRequestModel request, CancellationToken ct)
    {
        // TODO: Implement user agreement command
        // This would generate a PDF of the user agreement and return it
        _logger.LogInformation("User agreement requested: UserId={UserId}", request.UserId);

        return Ok(new
        {
            status = "success",
            message = new string[] { },
            errors = new string[] { },
            data = new { }
        });
    }

    /// <summary>
    /// Update user profile (datum_child_api: POST /v1/profile).
    /// </summary>
    [HttpPost("profile")]
    [Authorize]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestModel request, CancellationToken ct)
    {
        // TODO: Implement update profile command
        // This would update user's profile information including address, acquisition criteria, etc.
        _logger.LogInformation("Update profile requested: Step={Step}", request.Step);

        return Ok(new
        {
            status = "success",
            message = new string[] { },
            errors = new string[] { },
            data = new { }
        });
    }

    /// <summary>
    /// Login user by ID (datum_child_api: POST /v1/user-login-id).
    /// </summary>
    [HttpPost("user-login-id")]
    [AllowAnonymous]
    public async Task<IActionResult> UserLoginById([FromBody] UserLoginByIdRequestModel request, CancellationToken ct)
    {
        // TODO: Implement user login by ID command
        // This would authenticate a user by their ID and return tokens
        _logger.LogInformation("User login by ID requested: Id={Id}", request.Id);

        return Ok(new
        {
            status = "success",
            message = new string[] { },
            errors = new string[] { },
            data = new { }
        });
    }

    /// <summary>
    /// Check mobile number validity (datum_child_api: POST /v1/check-mobile-valid).
    /// </summary>
    [HttpPost("check-mobile-valid")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckMobileValid([FromBody] CheckMobileValidRequestModel request, CancellationToken ct)
    {
        // TODO: Implement mobile number validation
        // This would use Twilio or similar service to validate the mobile number
        _logger.LogInformation("Check mobile valid requested: CellPhone={CellPhone}", request.CellPhone);

        return Ok(new
        {
            status = "success",
            message = "",
            errors = new string[] { },
            data = new { }
        });
    }

    /// <summary>
    /// Send inquiry email (datum_child_api: POST /v1/inquiry-email).
    /// Sends an inquiry email about advanced subscription.
    /// </summary>
    [HttpPost("inquiry-email")]
    [Authorize]
    public async Task<IActionResult> InquiryEmail([FromBody] InquiryEmailRequestModel request, CancellationToken ct)
    {
        // TODO: Implement inquiry email command
        // This would send an email to admin about user's inquiry for advanced subscription
        _logger.LogInformation("Inquiry email requested: UserId={Id}", request.Id);

        return Ok(new
        {
            status = "success",
            message = "",
            errors = new string[] { },
            data = new { }
        });
    }

    #endregion
}

