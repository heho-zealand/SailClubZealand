namespace SailClubZealand
{
    // TODO rename to MembersRepository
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

        public Member Delete(int id)
        {
            var member = _members.Find(m => m.Id == id);
            if (member != null)
            {
                _members.Remove(member);
                return member;
            }
            throw new EntityNotFoundException("No such member, id: " + id);
            // alternativ til exception: return null;
        }
    }
}
