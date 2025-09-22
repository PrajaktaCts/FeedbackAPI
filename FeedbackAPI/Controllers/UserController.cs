using FeedbackAPI.Models;
using FeedbackAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;
        private readonly FeedbackDbContext _db;


        public UserController(IFeedbackService feedbackService, FeedbackDbContext db)
        {
            _feedbackService = feedbackService;
            _db = db;
        }

        // GET: api/<FeedbackController>
        [HttpGet("Users")]
        public IEnumerable<Users> GetAllUsers()
        {
            return _feedbackService.GetUsers();
        }

    }
}
