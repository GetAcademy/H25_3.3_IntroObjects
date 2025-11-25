namespace H25_3._3_IntroObjects
{
    internal class Demo1
    {
        public static void Run()
        {
            /*
             let terje1 = {
               firstName: 'Terje',
               birthYear: 1975,
             };
             let terje2 = {};
             terje.firstName = 'Terje';
             terje.birthYear = 1975;
             */

            Person terje1 = new Person
            {
                FirstName = "Terje",
                BirthYear = 1975
            };

            Person terje2 = new Person();
            terje2.FirstName = "Terje";
            terje2.BirthYear = 1975;

        }
    }
}
