// System.Console.Write("Teacher's Name --> ");
// var teacher = new Teacher(Console.ReadLine()!);

// System.Console.Write("Student's Name --> ");
// var student1 = new Student(Console.ReadLine()!);

// System.Console.Write("Student's Name --> ");
// var student2 = new Student(Console.ReadLine()!);

// Person[] people = new Person[] { teacher, student1, student2 };

// teacher.Explain();
// student1.Study();
// student2.Study();



// var book1 = new PhotoBook();
// Console.WriteLine(book1.GetNumberPages());

// var book2 = new PhotoBook(24);
// Console.WriteLine(book2.GetNumberPages());

// var bigBook = new BigPhotoBook();
// Console.WriteLine(bigBook.GetNumberPages());



System.Console.Write("Enter payment amount: ");
decimal inputAmount = Convert.ToDecimal(Console.ReadLine()!);

var cardPayment = new CreditCardPayment();

cardPayment.SetAmount(inputAmount);

if (cardPayment.Validate())
{
    cardPayment.ApplyDiscount(10);
    Console.WriteLine($"Amount after 10% discount: {cardPayment.GetAmount():F2}");
    cardPayment.ProcessPayment();
    cardPayment.LogTransaction();
}