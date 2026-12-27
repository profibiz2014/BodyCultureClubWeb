using Microsoft.AspNetCore.Mvc;
using BodyCultureClubWeb.Models;

namespace BodyCultureClubWeb.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index() => View();
    public IActionResult About() => View();
    public IActionResult Services() => View();
    public IActionResult SignatureExperiences() => View();
    //  public IActionResult Gallery() => View();
    //  public IActionResult Blog() => View();
    public IActionResult Contact() => View();
    public IActionResult Reservations() => View();
    public IActionResult Privacy() => View();
    public IActionResult Terms() => View();
    public new IActionResult NotFound() => View();

    [HttpPost]
    public IActionResult SubmitReservation([FromForm] ReservationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Phone) ||
            string.IsNullOrWhiteSpace(request.Date) ||
            string.IsNullOrWhiteSpace(request.Time) ||
            string.IsNullOrWhiteSpace(request.Guests))
        {
            return BadRequest(new
            {
                success = false,
                message = "Please fill in all required reservation fields."
            });
        }

        _logger.LogInformation(
            "New reservation for {Name} ({Phone}) on {Date} at {Time} for {Guests} guests.",
            request.FullName, request.Phone, request.Date, request.Time, request.Guests);

        return Ok(new
        {
            success = true,
            title = "Reservation Received",
            message = $"Thank you, {request.FullName}. Your booking for {request.Guests} on {request.Date} at {request.Time} has been received. We will confirm shortly."
        });
    }

    [HttpPost]
    public IActionResult SubmitContact([FromForm] ContactRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Please complete all required fields with a valid email address."
            });
        }

        _logger.LogInformation(
            "Contact inquiry from {Name} <{Email}> - Subject: {Subject}",
            request.Name, request.Email, request.Subject);

        return Ok(new
        {
            success = true,
            title = "Message Sent",
            message = $"Thank you for contacting Body Culture Club, {request.Name}. We will respond to your inquiry within 24 hours."
        });
    }

    [HttpPost]
    public IActionResult SubscribeNewsletter([FromForm] string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return BadRequest(new
            {
                success = false,
                message = "Please enter a valid email address."
            });
        }

        _logger.LogInformation("Newsletter subscription: {Email}", email);

        return Ok(new
        {
            success = true,
            title = "Subscribed!",
            message = "Thank you for subscribing to the Body Culture Club newsletter. Stay tuned for exclusive offers and events."
        });
    }
}
