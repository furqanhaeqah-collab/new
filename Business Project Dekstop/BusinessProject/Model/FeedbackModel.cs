using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessProject.Model
{
    public class FeedbackModel
    {
        public float rating;
        public string feedback;
        public string name;
        public FeedbackModel() { }
        public FeedbackModel(float rating, string feedback, string name)
        {
            this.rating = rating;
            this.feedback = feedback;
            this.name = name;
        }
        public override string ToString()
        {
            return rating + "," + feedback + "," + name;
        }
    }
}
