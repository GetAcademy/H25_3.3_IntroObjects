namespace H25_3._3_IntroObjects
{
    internal class Demo3
    {
        public static void Run()
        {
            /*
             let model = {
                currentPage: 'main',
                loggedInUser: 'terje',
                People: [
                    {
                       firstName: 'Terje',
                       birthYear: 1975,
                    },
                    {
                       firstName: 'Per',
                       birthYear: 1980,
                    },
                ];
             };
             */
            var model = new Model
            {
                CurrentPage = "main",
                LoggedInUser = "terje",
                People = new Person[]
            {
                new Person
                {
                    FirstName = "Terje",
                    BirthYear = 1975
                },
                new Person
                {
                    FirstName = "Per",
                    BirthYear = 1980
                }
            }
            };

            //Person[] People = new Person[2];
            //People[0] = new Person
            //{
            //    FirstName = "Terje",
            //    BirthYear = 1975
            //};
            //People[1] = new Person
            //{
            //    FirstName = "Per",
            //    BirthYear = 1980
            //};

        }
    }
}
