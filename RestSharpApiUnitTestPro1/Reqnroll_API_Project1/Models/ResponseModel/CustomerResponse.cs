using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reqnroll_API_Project1.Models.ResponseModel
{
    internal class CustomerResponse
    {
        public int cusId, dob;
        public string fname, lname;
        public skills Skill;
    }
}

public class skills
{
    public string name;
    public DateTime dateAcquired;
    public string BodyAwardingQualification;
}
