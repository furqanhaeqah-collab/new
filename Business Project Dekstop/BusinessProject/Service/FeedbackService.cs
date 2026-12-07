using BusinessProject.Model;
using BusinessProject.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Service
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
        public bool Find(string name)
        {
            foreach (var feedback in FeedbackList)
            {
                if (name == feedback.name)
                {
                    return true;
                }
            }
            return false;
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
