using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubZealand
{
    public class MemberRepository
    {
        private List<Member> _members = new List<Member>();
        private int _nextId = 1;

        public Member Add(Member member)
        {
            //mangler tjek for null
            member.Id = _nextId++;
            _members.Add(member);
            return member;
        }
    }
}
