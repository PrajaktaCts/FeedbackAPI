using FeedbackAPI.Models;

namespace FeedbackAPI.Services
{
    public interface IFeedbackService 
    {
        public List<UserComments> GetAllComments();
        public void AddUserComments(UserComments comments);
        public UserComments GetCommentBySection(string name);
        public UserComments GetCommentbyUserId(int userId);
        public List<Users> GetUsers();
        public UserComments UpdateFeedbackbyuserID(int fId, UserComments feedback);
        public UserComments DeleteFeedbackbyuserID(int fId);
    }
}
