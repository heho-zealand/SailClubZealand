using SailClubZealand;

namespace UnitTestMemberRepository
{
    public class MembersRepositoryTest
    {
        private MemberRepository repo;

        // xUnit, constructor køres automatisk før hver testmetode, så repo er "frisk" til hver testmetode.
        public MembersRepositoryTest()
        {
            repo = new MemberRepository();
            repo.Add(new Member { Name = "John Doe" });
            repo.Add(new Member { Name = "Jane Doe" });
            repo.Add(new Member { Name = "Jack Doe" });
            repo.Add(new Member { Name = "Jill Doe" });
        }

        [Fact]
        public void TestDelete()
        {
            Member deletedMember = repo.Delete(1);
            Assert.True("John Doe" == deletedMember.Name);
            Assert.Throws<EntityNotFoundException>(() => repo.Delete(1));

            // jeg ville teste om repo.Delete virkelig fjernede medlemmet fra listen, men det er ikke muligt, da listen er private. Derfor kan jeg ikke teste om repo.Delete virkelig fjernede medlemmet fra listen.
            // men det kan jeg ikke da repo.Get ikke er implementeret.
            // Må jeg lave en ny branch til repo.Get før branch med delete er merged? Eller skal jeg lave en ny branch med både repo.Get og repo.Delete?
        }
    }
}
