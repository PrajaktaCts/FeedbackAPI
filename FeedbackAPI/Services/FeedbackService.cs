using FeedbackAPI.Models;
using System.Linq;

namespace FeedbackAPI.Services
{
    public class FeedbackService : IFeedbackService
    {
        public static FeedbackDbContext _DbContext;

        public FeedbackService(FeedbackDbContext DbContext)
        {
            _DbContext = DbContext;
        }

        public List<UserComments> GetAllComments()
        {
            return _DbContext.userComments.ToList();

        }
        public void AddUserComments(UserComments comments)
        {
            _DbContext.userComments.Add(comments);
            _DbContext.SaveChanges();
        }

        public UserComments GetCommentBySection(string name)
        {
            return _DbContext.userComments.Where(comm => comm.Section.StartsWith(name)).FirstOrDefault();

        }
        public UserComments GetCommentbyUserId(int userId)
        {
            return _DbContext.userComments.FirstOrDefault(user => user.User_ID == userId);

        }

        public List<Users> GetUsers()
        {
            return _DbContext.users.ToList();

        }
        public UserComments UpdateFeedbackbyuserID(int fId, UserComments feedback)
        {
            var comment = _DbContext.userComments.FirstOrDefault(f => f.Id == fId);
            if (comment == null)
            {
                return null;
            }
            //_DbContext.userComments.Update(comment);
            comment.Section = feedback.Section;
            comment.Like = feedback.Like;
            comment.Dislike = feedback.Dislike;
            comment.Rating = feedback.Rating;
            comment.OverallRating = feedback.OverallRating;
            comment.WorkedWell = feedback.WorkedWell;
            comment.Improved = feedback.Improved;
            comment.Comments = feedback.Comments;
            comment.CreatedTime = DateTime.Now;
            _DbContext.SaveChanges();
            return comment;

        }
        public UserComments DeleteFeedbackbyuserID(int fId)
        {
            var feedback=_DbContext.userComments.FirstOrDefault(f => f.Id == fId);
            if (feedback == null)
            {
                return null;
            }
            _DbContext.userComments.Remove(feedback);
            _DbContext.SaveChanges();
            return feedback;

        }
    }
}
