using System;

namespace OOP_Task
{
    public abstract class Member
    {
        protected string name;
        protected int memberId;

        // Base constructor (call with : base(name, memberId))
        protected Member(string name, int memberId)
        {
            this.name = name;
            this.memberId = memberId;
        }

        public string get_name() { return name; }
        public void set_name(string name) { this.name = name; }

        public int get_memberId() { return memberId; }
        public void set_memberId(int memberId) { this.memberId = memberId; }

        public void displayInfo()
        {
            Console.WriteLine("memberId=" + memberId);
            Console.WriteLine("Name is:" + name);
        }

        // Abstract method
        public abstract double CalculateLateFee(int daysLate);
    }
}
