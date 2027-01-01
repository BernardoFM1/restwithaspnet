using RESTWITHASPNET10.Model;

namespace RESTWITHASPNET10.Services.Implementations
{
    public class PeopleServicesImpl : IPersonService
    {
        public List<Person> FindAll()
        {
            List<Person> persons = new List<Person>();
            for (int i = 0; i < 8; i++)
            {
                var person = MockPerson(i);
                persons.Add(person);
            }
            return persons;
        }

        public Person FindById(long id)
        {
            var person = MockPerson((int)id);

            return person;
        }

        public Person Update(Person person)
        {
            throw new NotImplementedException();
        }

        public Person Create(Person person)
        {
            throw new NotImplementedException();
        }

        public void Delete(long id)
        {
            throw new NotImplementedException();
        }

        private Person MockPerson(int i)
        {
            var person = new Person
            {
                Id = new Random().Next(1, 1000),
                FirstName = "John" + i,
                LastName = "Doe" + i,
                Adress = "123 Main Street" + i,
                Gender = (i % 2 == 0) ? "Female" : "Male",

            };

            return person;
        }

     
    }
}
