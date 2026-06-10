using BOOKINGSYSTEM.Interfaces;
using BOOKINGSYSTEM.Models;
using BOOKINGSYSTEM.Services;

DataService dataService = new();

List<Movie> movies = dataService.LoadMovies();
List<Theater> theaters = dataService.LoadTheaters();
List<Show> shows = dataService.LoadShows();
List<Customer> customers = dataService.LoadCustomers();

FileService fileService = new();
INotificationService notificationService =
    new EmailNotificationService();

int bookingId = 1;

while (true)
{
    Console.WriteLine("\n==============================");
    Console.WriteLine("MOVIE TICKET BOOKING SYSTEM");
    Console.WriteLine("==============================");
    Console.WriteLine("1. View Movies");
    Console.WriteLine("2. View Customers");
    Console.WriteLine("3. Book Ticket");
    Console.WriteLine("4. View Booking History");
    Console.WriteLine("5. Exit");

    Console.Write("Choose Option : ");

    int choice =
        Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            foreach (var movie in movies)
            {
                Console.WriteLine();
                Console.WriteLine($"{movie.MovieId}. {movie.MovieName}");
                Console.WriteLine($"Language : {movie.Language}");
                Console.WriteLine($"Duration : {movie.Duration}");
                Console.WriteLine($"Price : ₹{movie.TicketPrice}");
            }
            break;
        case 2:
            foreach (var customer in customers)
            {
                Console.WriteLine();
                Console.WriteLine($"{customer.CustomerId}. {customer.CustomerName}");
                Console.WriteLine($"Balance : ₹{customer.WalletBalance}");
            }
            break;
        case 3:
            Console.WriteLine("\nAVAILABLE CUSTOMERS");

            foreach (var customer in customers)
            {
                Console.WriteLine(
                    $"{customer.CustomerId}. {customer.CustomerName}");
            }

            Console.Write("\nChoose Customer Id : ");
            int customerId = Convert.ToInt32(Console.ReadLine());

            Customer customerObj =
                customers.FirstOrDefault(c => c.CustomerId == customerId)!;

            if (customerObj == null)
            {
                Console.WriteLine("Invalid Customer");
                break;
            }

            Console.WriteLine("\nAVAILABLE MOVIES");

            foreach (var movie in movies)
            {
                Console.WriteLine($"{movie.MovieId}. {movie.MovieName}");
            }

            Console.Write("\nChoose Movie Id : ");
            int movieId = Convert.ToInt32(Console.ReadLine());


            Movie movieObj =
            movies.FirstOrDefault(m => m.MovieId == movieId)!;
            if (movieObj == null)
            {
                Console.WriteLine("Invalid Movie");
                break;
            }

            Console.WriteLine("\nAVAILABLE SHOWS");

            var movieShows =
                shows.Where(
                    s => s.MovieId == movieId)
                .ToList();

            foreach (var show in movieShows)
            {
                Console.WriteLine(
                    $"{show.ShowId}. {show.ShowTime}");
            }

            Console.Write("\nChoose Show Id : ");
            int showId = Convert.ToInt32(Console.ReadLine());

            Show showObj =
                movieShows.FirstOrDefault(s => s.ShowId == showId)!;

            if (showObj == null)
            {
                Console.WriteLine("Invalid Show");
                break;
            }

            Console.Write("\nEnter Ticket Count : ");
            int ticketCount =
                Convert.ToInt32(Console.ReadLine());

            if (ticketCount <= 0)
            {
                Console.WriteLine(
                    "Invalid Ticket Count");
                break;
            }

            decimal amount = movieObj.TicketPrice * ticketCount;

            Console.WriteLine();
            Console.WriteLine($"Movie Price : ₹{movieObj.TicketPrice}");
            Console.WriteLine($"Ticket Count : {ticketCount}");
            Console.WriteLine($"Amount : ₹{amount}");

            Console.WriteLine();
            Console.WriteLine($"Customer Balance : ₹{customerObj.WalletBalance}");
            Console.WriteLine($"Required Amount : ₹{amount}");

            if (customerObj.WalletBalance < amount)
            {
                Console.WriteLine();
                Console.WriteLine("Insufficient Balance");
                Console.WriteLine("Booking Failed");
                break;
            }

            Console.WriteLine();
            Console.WriteLine("1. UPI");
            Console.WriteLine("2. Card");

            Console.Write("\nChoose Payment Method : ");

            int paymentChoice =
                Convert.ToInt32(Console.ReadLine());

            IPaymentService paymentService;

            if (paymentChoice == 1)
            {
                paymentService = new UpiPaymentService();
            }
            else
            {
                paymentService = new CardPaymentService();
            }

            decimal beforeBalance = customerObj.WalletBalance;

            customerObj.WalletBalance -= amount;

            Console.WriteLine();
            Console.WriteLine($"Before Balance : ₹{beforeBalance}");
            Console.WriteLine($"After Balance : ₹{customerObj.WalletBalance}");

            Theater theaterObj =
                theaters.First(t => t.TheaterId == showObj.TheaterId);

            Booking booking = new Booking
            {
                BookingId = bookingId++,
                CustomerName = customerObj.CustomerName,
                MovieName = movieObj.MovieName,
                TheaterName = theaterObj.TheaterName,
                ShowTime = showObj.ShowTime,
                TicketCount = ticketCount,
                Amount = amount,
                RemainingBalance = customerObj.WalletBalance,
                BookingDate = DateTime.Now
            };

            BookingService bookingService =
                new BookingService(paymentService, notificationService, fileService);

            bookingService.BookTicket(booking);
            break;

        case 4:

            fileService.DisplayBookings();
            break;

        case 5:

            Console.WriteLine("Application Closed");

            return;
    }
}