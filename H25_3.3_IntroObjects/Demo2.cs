namespace H25_3._3_IntroObjects
{
    internal class Demo2
    {
        public static void Run()
        {
            /*
             let people = [
                {
                   firstName: 'Terje',
                   birthYear: 1975,
                },
                {
                   firstName: 'Per',
                   birthYear: 1980,
                },
            ];
             */

            Person[] people = new Person[]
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
            };

            //Person[] people = new Person[2];
            //people[0] = new Person
            //{
            //    FirstName = "Terje",
            //    BirthYear = 1975
            //};
            //people[1] = new Person
            //{
            //    FirstName = "Per",
            //    BirthYear = 1980
            //};

        }
    }
}
