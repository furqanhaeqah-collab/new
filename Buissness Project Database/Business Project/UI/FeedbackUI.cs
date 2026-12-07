using Business_Project.Model;
using Business_Project.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.UI
{
    public class FeedbackUI
    {
        private readonly FeedbackService _service;
        private List<FeedbackModel> FeedbackList;
        public FeedbackUI()
        {
            _service = new FeedbackService();
            FeedbackList = _service.GetAll();
        }
        public void Add(FeedbackModel review)
        {
            // Code for Send Feedback
            Console.Write("Enter rating: ");
            review.rating = float.Parse(Console.ReadLine());
            Console.Write("Enter feedback: ");
            review.feedback = Console.ReadLine();
            Console.Write("Enter your name: ");
            review.name = Console.ReadLine();
            _service.Add(review);
        }
        public void Update(FeedbackModel review)
        {
            // Code for Update Feedback
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            review = _service.Find(name);
            if (review == null)
            {
                Console.WriteLine("Invalid name");
                Console.WriteLine("No record found under this name: " + name);
            }
            else
            {
                Console.Write("Enter new rating: ");
                review.rating = float.Parse(Console.ReadLine());
                Console.Write("Enter new feedback: ");
                review.feedback = Console.ReadLine();
                _service.Update(review);
                Console.WriteLine("Feedback updated successfully");
            }
            Console.ReadKey();
        }
        public void View()
        {
            // Code for View Rating and feedback
            Console.WriteLine("Product Rating\tProduct Feedback\tName");
            for (int i = 0; i < FeedbackList.Count; i++)
            {
                Console.WriteLine(FeedbackList[i].rating + "\t" + FeedbackList[i].feedback + "\tby:" + FeedbackList[i].name);
            }
            Console.ReadKey();
        }
        public void Find(FeedbackModel review)
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            review = _service.Find(name);
            if (review == null)
            {
                Console.WriteLine("Invalid name");
                Console.WriteLine("No record found under this name: " + name);
            }
            else
            {
                Console.WriteLine("Product Rating\tProduct Feedback\tName");
                Console.WriteLine(review.rating + "\t" + review.feedback + "\tby:" + review.name);
            }
            Console.ReadKey();
        }
        public void Delete(FeedbackModel review)
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            bool isDeleted = _service.Delete(name);
            if (!isDeleted)
            {
                Console.WriteLine("Invalid name");
                Console.WriteLine("No record found under this name: " + name);
            }
            else
            {
                Console.WriteLine("Feedback deleted successfully");
            }
            Console.ReadKey();
        }
    }
}
