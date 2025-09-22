using FeedbackAPI.Models;
using FeedbackAPI.Services;
using Microsoft.AspNetCore.Mvc;


namespace FeedbackAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;
        private readonly FeedbackDbContext _db;


        public FeedbackController(IFeedbackService feedbackService, FeedbackDbContext db)
        {
            _feedbackService = feedbackService;
            _db = db;
        }

        // GET: api/<FeedbackController>
        [HttpGet("Comments")]
        public IEnumerable<UserComments> GetComments()
        {
            return _feedbackService.GetAllComments();
        }

        [HttpGet("User")]
        public UserComments GetCommentbyUserId(int userID)
        {
            return _feedbackService.GetCommentbyUserId(userID);
        }

        // GET api/<FeedbackController>/5
        [HttpGet("{sectionName}")]
        public ActionResult<UserComments> GetCommentBySection(string sectionName)
        {
            var comments= _feedbackService.GetCommentBySection(sectionName);
            
            return comments;
        }

        // POST api/<FeedbackController>
        //[HttpPost]
        //public IActionResult AddComments(UserComments comment)
        //{
        //    _db.Add(comment);

        //    _db.SaveChanges();
        //    return Ok();
        //}


        //[HttpPost("add-comment")]
        [HttpPost]
        public async Task<IActionResult> AddComments([FromForm] UserComments comment, IFormFile? screenshotFile)
        {
            if (screenshotFile != null)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "screenshots");
                Directory.CreateDirectory(folderPath);

                // Sanitize and generate unique filename
                var baseName = Path.GetFileNameWithoutExtension(screenshotFile.FileName)
                                   .Replace(" ", "_")
                                   .Replace(":", "_")
                                   .Replace("/", "_");
                var fileExtension = Path.GetExtension(screenshotFile.FileName);
                var fileName = $"{Guid.NewGuid()}_{baseName}{fileExtension}";
                var filePath = Path.Combine(folderPath, fileName);

                // Save file to disk
                using var stream = new FileStream(filePath, FileMode.Create);
                await screenshotFile.CopyToAsync(stream);

                // Store relative path for frontend access
                comment.Screenshot = $"{fileName}";
            }

            _db.Add(comment); // Call your service method
            _db.SaveChanges();
            return Ok();

        }

        [HttpGet("download/{filename}")]
        public IActionResult DownloadImage(string filename)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "screenshots", filename); // ✅ Rooted path

            if (!System.IO.File.Exists(path))
                return NotFound();

            var mimeType = "application/octet-stream";
            return PhysicalFile(path, mimeType, filename);
        }


        // PUT api/<FeedbackController>/5
        [HttpPut("Update/{feedbackId}")]
        public IActionResult Update(int feedbackId, [FromBody] UserComments feedback)
        {
            //if (feedbackId != feedback.Id)
            //{
            //    return BadRequest("Feedback ID mismatch.");
            //}
            var comment= _feedbackService.UpdateFeedbackbyuserID(feedbackId,feedback);
            if (comment == null)
            {
                return NotFound($"Feedback with ID {feedbackId} not found.");
            }
            return Ok(feedback);
        }

        // DELETE api/<FeedbackController>/5
        [HttpDelete("Delete/{feedbackId}")]
        public IActionResult DeleteFeedback(int feedbackId)
        {
            var feedback=_feedbackService.DeleteFeedbackbyuserID(feedbackId);
            if (feedback == null)
            {
                return Ok($"Feedback with ID {feedbackId} not found.");
            }
            return Ok(feedback);

        }
    }
}
