using Business_Project.Model;
using Business_Project.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Project.Service
{
    public class FeedbackService
    {
        private readonly FeedbackRepo _repositry;
        private List<FeedbackModel> FeedbackList;
        public FeedbackService()
        {
            _repositry = new FeedbackRepo();
            FeedbackList = _repositry.GetAll();
        }
        public List<FeedbackModel> GetAll()
        {
            return _repositry.GetAll();
        }
        public FeedbackModel Find(string name)
        {
            foreach (var feedback in FeedbackList)
            {
                if (name == feedback.name)
                {
                    return feedback;
                }
            }
            return null;
        }
        public bool Add(FeedbackModel review)
        {
            return _repositry.Create(review);
        }
        public bool Delete(string name)
        {
            return _repositry.Delete(name);
        }
    }
}
