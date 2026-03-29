using Microsoft.AspNetCore.Mvc;

namespace Views.ViewComponents
{
    public class RecentCommentsViewComponent : ViewComponent
    {

        /*
         * create a folder in proj level as ViewComponents and add this class 
         * then in shared folder --Components-- add a folder with same name as class with out viewcomponent extention.
         * then add a --Default.cs-- file 
         * 
         * this is the flow to create a VIEWCOMPONENT in ASP.NET CORE MVC
         */

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Simulate fetching recent comments from a data source
            var comments =GetRecentComments();
            return View(comments);
        }

        private List<string> GetRecentComments()
        {
            // This is just a placeholder. In a real application, you would fetch this data from a database or an API.
            return new List<string>
            {
                "Great post! Thanks for sharing.",
                "I found this article very helpful.",
                "Can you provide more details on this topic?",
                "I disagree with some points mentioned here.",
                "Looking forward to your next post!"
            };
        }

    }
}
