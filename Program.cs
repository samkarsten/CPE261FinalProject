using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

// ===================== INTERFACES =====================
interface IDisplayable
{
    string GetInfo();
}

// used when saving to the text files
interface ISaveable
{
    string ToFileLine();
}

// ===================== USER ACCOUNTS (ABSTRACT CLASS + INHERITANCE) =====================
abstract class User : ISaveable
{
    private string username;
    private string password;
    private string fullName;

    public User(string username, string password, string fullName)
    {
        this.username = username;
        this.password = password;
        this.fullName = fullName;
    }

    public string Username
    {
        get { return username; }
    }

    public string Password
    {
        get { return password; }
    }

    public string FullName
    {
        get { return fullName; }
    }

    // each type of user gives its own role name
    public abstract string GetRole();

    // one line in users.txt: Role|Username|Password|FullName
    public string ToFileLine()
    {
        return GetRole() + "|" + Username + "|" + Password + "|" + FullName;
    }
}

class Admin : User
{
    public Admin(string username, string password, string fullName)
        : base(username, password, fullName)
    {
    }

    public override string GetRole()
    {
        return "Admin";
    }
}

class Staff : User
{
    public Staff(string username, string password, string fullName)
        : base(username, password, fullName)
    {
    }

    public override string GetRole()
    {
        return "Staff";
    }
}

class Customer : User
{
    public Customer(string username, string password, string fullName)
        : base(username, password, fullName)
    {
    }

    public override string GetRole()
    {
        return "Customer";
    }
}

// ===================== PETS (ABSTRACT CLASS + INHERITANCE) =====================
abstract class Pet : IDisplayable, ISaveable
{
    private string petId;
    private string name;
    private string owner;      // username of the customer who owns the pet
    private DateTime birthDate;

    public Pet(string petId, string name, string owner, DateTime birthDate)
    {
        this.petId = petId;
        this.name = name;
        this.owner = owner;
        this.birthDate = birthDate;
    }

    public string PetId
    {
        get { return petId; }
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public string Owner
    {
        get { return owner; }
        set { owner = value; }
    }

    public DateTime BirthDate
    {
        get { return birthDate; }
    }

    // Each species must provide its own species name and vaccine interval
    public abstract string GetSpecies();
    public abstract int GetInterval();

    public string GetInfo()
    {
        return PetId + " | " + Name + " | " + GetSpecies() + " | " + Owner
               + " | Born: " + BirthDate.ToString("yyyy-MM-dd");
    }

    // one line in pets.txt: Species|PetId|Name|Owner|BirthDate
    public string ToFileLine()
    {
        return GetSpecies() + "|" + PetId + "|" + Name + "|" + Owner + "|" + BirthDate.ToString("yyyy-MM-dd");
    }
}

class Dog : Pet
{
    public Dog(string petId, string name, string owner, DateTime birthDate)
        : base(petId, name, owner, birthDate)
    {
    }

    public override string GetSpecies()
    {
        return "Dog";
    }

    // sample value only (months)
    public override int GetInterval()
    {
        return 12;
    }
}

class Cat : Pet
{
    public Cat(string petId, string name, string owner, DateTime birthDate)
        : base(petId, name, owner, birthDate)
    {
    }

    public override string GetSpecies()
    {
        return "Cat";
    }

    // sample value only (months)
    public override int GetInterval()
    {
        return 6;
    }
}

// ===================== VACCINE RECORD =====================
class VaccineRecord : IDisplayable, ISaveable
{
    private string petId;
    private string vaccineName;
    private DateTime dateGiven;
    private DateTime nextDueDate;

    public VaccineRecord(string petId, string vaccineName, DateTime dateGiven, int interval)
    {
        this.petId = petId;
        this.vaccineName = vaccineName;
        this.dateGiven = dateGiven;
        this.nextDueDate = dateGiven.AddMonths(interval);
    }

    public string PetId
    {
        get { return petId; }
    }

    public string VaccineName
    {
        get { return vaccineName; }
    }

    public DateTime DateGiven
    {
        get { return dateGiven; }
    }

    public DateTime NextDueDate
    {
        get { return nextDueDate; }
    }

    public string GetInfo()
    {
        return VaccineName + " | Given: " + DateGiven.ToString("yyyy-MM-dd")
               + " | Next due: " + NextDueDate.ToString("yyyy-MM-dd");
    }

    // one line in vaccines.txt: PetId|VaccineName|DateGiven
    public string ToFileLine()
    {
        return PetId + "|" + VaccineName + "|" + DateGiven.ToString("yyyy-MM-dd");
    }
}

// ===================== INVENTORY ITEM =====================
class InventoryItem : ISaveable
{
    private string name;
    private string category;
    private int quantity;
    private string unit;
    private int usedPerService;   // how much is used up for ONE service (0 = equipment, not used up)

    public InventoryItem(string name, string category, int quantity, string unit, int usedPerService)
    {
        this.name = name;
        this.category = category;
        this.quantity = quantity;
        this.unit = unit;
        this.usedPerService = usedPerService;
    }

    public string Name
    {
        get { return name; }
    }

    public string Category
    {
        get { return category; }
    }

    public int Quantity
    {
        get { return quantity; }
        set { quantity = value; }
    }

    public string Unit
    {
        get { return unit; }
    }

    public int UsedPerService
    {
        get { return usedPerService; }
    }

    // the service that uses this item ("All" = every service)
    public string GetServiceName()
    {
        if (category == "Vaccine and Medical Supplies")
        {
            return "Rabies Vaccination";
        }
        if (category == "Grooming Supplies")
        {
            return "Pet Grooming";
        }
        if (category == "Consultation Equipment")
        {
            return "Pet Consultation";
        }
        if (category == "Spaying and Neutering Supplies")
        {
            return "Spaying and Neutering";
        }
        return "All";
    }

    // true if this item is used up when that service is done
    public bool IsUsedFor(string serviceName)
    {
        if (usedPerService == 0)
        {
            return false;
        }
        return GetServiceName() == "All" || GetServiceName() == serviceName;
    }

    // low stock when there is not enough for 5 more services
    public bool IsLow()
    {
        if (usedPerService == 0)
        {
            return quantity < 1;
        }
        return quantity < usedPerService * 5;
    }

    // one line in inventory.txt: Name|Category|Quantity|Unit|UsedPerService
    public string ToFileLine()
    {
        return Name + "|" + Category + "|" + Quantity + "|" + Unit + "|" + UsedPerService;
    }
}

// ===================== SERVICES (ABSTRACT CLASS + POLYMORPHISM) =====================
abstract class Service : ISaveable
{
    private string name;
    private double price;
    private bool isVaccination;

    public Service(string name, double price, bool isVaccination)
    {
        this.name = name;
        this.price = price;
        this.isVaccination = isVaccination;
    }

    public string Name
    {
        get { return name; }
    }

    public double Price
    {
        get { return price; }
    }

    public bool IsVaccination
    {
        get { return isVaccination; }
    }

    // each kind of service has its own payment rule
    public abstract double GetDownPayment();        // amount to pay when booking
    public abstract string GetPaymentRule();        // text shown in the tables
    public abstract string GetBookingPaymentName(); // name of the payment made when booking
    public abstract string GetFinalPaymentName();   // name of the payment made on the day of the service
    public abstract string GetTypeCode();           // saved in the file

    // one line in services.txt: Type|Name|Price|IsVaccination
    public string ToFileLine()
    {
        return GetTypeCode() + "|" + Name + "|" + Price.ToString("F2", CultureInfo.InvariantCulture) + "|" + IsVaccination;
    }

    // shows money like PHP 1,250.00
    public static string Peso(double amount)
    {
        return "PHP " + amount.ToString("N2", CultureInfo.InvariantCulture);
    }
}

// pay the whole price when booking (rabies vaccination, grooming)
class FullPaymentService : Service
{
    public FullPaymentService(string name, double price, bool isVaccination)
        : base(name, price, isVaccination)
    {
    }

    public override double GetDownPayment()
    {
        return Price;
    }

    public override string GetPaymentRule()
    {
        return "Pay in full when booking";
    }

    public override string GetBookingPaymentName()
    {
        return "Full Payment";
    }

    public override string GetFinalPaymentName()
    {
        return "Full Payment";
    }

    public override string GetTypeCode()
    {
        return "Full";
    }
}

// pay on the day of the service (consultation)
class PayUponService : Service
{
    public PayUponService(string name, double price, bool isVaccination)
        : base(name, price, isVaccination)
    {
    }

    public override double GetDownPayment()
    {
        return 0;
    }

    public override string GetPaymentRule()
    {
        return "Pay upon service";
    }

    public override string GetBookingPaymentName()
    {
        return "No payment yet";
    }

    public override string GetFinalPaymentName()
    {
        return "Payment upon Service";
    }

    public override string GetTypeCode()
    {
        return "Later";
    }
}

// 50% down payment when booking, 50% balance on the day of the service (spaying and neutering)
class DownPaymentService : Service
{
    public DownPaymentService(string name, double price, bool isVaccination)
        : base(name, price, isVaccination)
    {
    }

    public override double GetDownPayment()
    {
        return Price * 0.5;
    }

    public override string GetPaymentRule()
    {
        return "50% down payment, 50% balance";
    }

    public override string GetBookingPaymentName()
    {
        return "50% Down Payment";
    }

    public override string GetFinalPaymentName()
    {
        return "50% Balance";
    }

    public override string GetTypeCode()
    {
        return "Down";
    }
}

// ===================== BOOKING =====================
class Booking : ISaveable
{
    private string bookingNo;
    private string customerUsername;
    private string petId;
    private string petName;
    private string serviceName;
    private DateTime bookingDate;
    private int hour;
    private double totalPrice;
    private double amountPaid;
    private bool isCancelled;
    private bool isCompleted;

    public Booking(string bookingNo, string customerUsername, string petId, string petName, string serviceName,
                   DateTime bookingDate, int hour, double totalPrice)
    {
        this.bookingNo = bookingNo;
        this.customerUsername = customerUsername;
        this.petId = petId;
        this.petName = petName;
        this.serviceName = serviceName;
        this.bookingDate = bookingDate;
        this.hour = hour;
        this.totalPrice = totalPrice;
        this.amountPaid = 0;
        this.isCancelled = false;
        this.isCompleted = false;
    }

    public string BookingNo
    {
        get { return bookingNo; }
    }

    public string CustomerUsername
    {
        get { return customerUsername; }
    }

    public string PetId
    {
        get { return petId; }
    }

    public string PetName
    {
        get { return petName; }
    }

    public string ServiceName
    {
        get { return serviceName; }
    }

    public DateTime BookingDate
    {
        get { return bookingDate; }
    }

    public int Hour
    {
        get { return hour; }
    }

    public double TotalPrice
    {
        get { return totalPrice; }
    }

    public double AmountPaid
    {
        get { return amountPaid; }
    }

    public bool IsCancelled
    {
        get { return isCancelled; }
    }

    public bool IsCompleted
    {
        get { return isCompleted; }
    }

    public void AddPayment(double amount)
    {
        amountPaid = amountPaid + amount;
    }

    public void Cancel()
    {
        isCancelled = true;
    }

    public void Complete()
    {
        isCompleted = true;
    }

    // used when the booking is loaded from the file
    public void Load(double amountPaid, bool isCancelled, bool isCompleted)
    {
        this.amountPaid = amountPaid;
        this.isCancelled = isCancelled;
        this.isCompleted = isCompleted;
    }

    public double GetBalance()
    {
        return totalPrice - amountPaid;
    }

    // Unpaid / Partially Paid / Fully Paid / Cancelled
    public string GetPaymentStatus()
    {
        if (isCancelled)
        {
            return "Cancelled";
        }
        if (amountPaid >= totalPrice - 0.001)
        {
            return "Fully Paid";
        }
        if (amountPaid > 0)
        {
            return "Partially Paid";
        }
        return "Unpaid";
    }

    public string GetTimeText()
    {
        return DoctorSchedule.FormatHour(hour);
    }

    // one line in bookings.txt:
    // BookingNo|Customer|PetId|PetName|Service|Date|Hour|Total|Paid|Cancelled|Completed
    public string ToFileLine()
    {
        string cancelled = "0";
        if (isCancelled)
        {
            cancelled = "1";
        }

        string completed = "0";
        if (isCompleted)
        {
            completed = "1";
        }

        return BookingNo + "|" + CustomerUsername + "|" + PetId + "|" + PetName + "|" + ServiceName + "|"
               + BookingDate.ToString("yyyy-MM-dd") + "|" + Hour + "|"
               + TotalPrice.ToString("F2", CultureInfo.InvariantCulture) + "|"
               + AmountPaid.ToString("F2", CultureInfo.InvariantCulture) + "|" + cancelled + "|" + completed;
    }
}

// ===================== RECEIPT (ONE RECEIPT PER PAYMENT) =====================
class Receipt : ISaveable
{
    private string receiptNo;
    private DateTime dateIssued;
    private string customerUsername;
    private string petId;
    private string petName;
    private string bookingNo;
    private string serviceName;
    private string description;     // for example: Full Payment, 50% Down Payment, 50% Balance
    private double serviceTotal;
    private double amount;          // the amount paid in this receipt
    private double balance;         // what is still unpaid after this payment
    private string processedBy;

    public Receipt(string receiptNo, DateTime dateIssued, string customerUsername, string petId, string petName,
                   string bookingNo, string serviceName, string description, double serviceTotal,
                   double amount, double balance, string processedBy)
    {
        this.receiptNo = receiptNo;
        this.dateIssued = dateIssued;
        this.customerUsername = customerUsername;
        this.petId = petId;
        this.petName = petName;
        this.bookingNo = bookingNo;
        this.serviceName = serviceName;
        this.description = description;
        this.serviceTotal = serviceTotal;
        this.amount = amount;
        this.balance = balance;
        this.processedBy = processedBy;
    }

    public string ReceiptNo
    {
        get { return receiptNo; }
    }

    public DateTime DateIssued
    {
        get { return dateIssued; }
    }

    public string CustomerUsername
    {
        get { return customerUsername; }
    }

    public string PetName
    {
        get { return petName; }
    }

    public string ServiceName
    {
        get { return serviceName; }
    }

    public string Description
    {
        get { return description; }
    }

    public double Amount
    {
        get { return amount; }
    }

    public string ProcessedBy
    {
        get { return processedBy; }
    }

    // one line in receipts.txt:
    // ReceiptNo|Date|Customer|PetId|PetName|BookingNo|Service|Description|ServiceTotal|Amount|Balance|ProcessedBy
    public string ToFileLine()
    {
        return receiptNo + "|" + dateIssued.ToString("yyyy-MM-dd HH:mm") + "|" + customerUsername + "|" + petId
               + "|" + petName + "|" + bookingNo + "|" + serviceName + "|" + description + "|"
               + serviceTotal.ToString("F2", CultureInfo.InvariantCulture) + "|"
               + amount.ToString("F2", CultureInfo.InvariantCulture) + "|"
               + balance.ToString("F2", CultureInfo.InvariantCulture) + "|" + processedBy;
    }

    public void Print()
    {
        Console.WriteLine();
        Console.WriteLine("=============== PET CLINIC AND SHOP ===============");
        Console.WriteLine("                     RECEIPT");
        Console.WriteLine("Receipt No   : " + receiptNo);
        Console.WriteLine("Date         : " + dateIssued.ToString("yyyy-MM-dd HH:mm"));
        Console.WriteLine("Customer     : " + customerUsername);
        Console.WriteLine("Pet          : " + petId + " - " + petName);
        Console.WriteLine("Booking No   : " + bookingNo);
        Console.WriteLine("Processed by : " + processedBy);
        Console.WriteLine("---------------------------------------------------");
        Console.WriteLine("Service      : " + serviceName);
        Console.WriteLine("Payment type : " + description);
        Console.WriteLine("---------------------------------------------------");
        Console.WriteLine("Service total".PadRight(30) + Service.Peso(serviceTotal).PadLeft(20));
        Console.WriteLine("Amount paid now".PadRight(30) + Service.Peso(amount).PadLeft(20));
        Console.WriteLine("Balance".PadRight(30) + Service.Peso(balance).PadLeft(20));
        Console.WriteLine("===================================================");
        Console.WriteLine("Thank you for choosing us!");
    }
}

// ===================== DOCTOR SCHEDULE (AVAILABILITY) =====================
class DoctorSchedule
{
    private int[] openHour = new int[7];     // index 0 = Sunday, 1 = Monday ... 6 = Saturday
    private int[] closeHour = new int[7];
    private string scheduleFile = "schedule.txt";

    public DoctorSchedule()
    {
        // default: Monday to Friday 9:00 AM - 5:00 PM, Saturday 9:00 AM - 12:00 PM, Sunday closed
        for (int i = 1; i <= 5; i++)
        {
            openHour[i] = 9;
            closeHour[i] = 17;
        }
        openHour[6] = 9;
        closeHour[6] = 12;
        openHour[0] = 0;
        closeHour[0] = 0;
    }

    // 24-hour number to text, for example 17 -> 5:00 PM
    public static string FormatHour(int hour)
    {
        int h = hour % 12;
        if (h == 0)
        {
            h = 12;
        }

        string suffix = "AM";
        if (hour >= 12)
        {
            suffix = "PM";
        }

        return h + ":00 " + suffix;
    }

    public bool IsOpen(DayOfWeek day)
    {
        int d = (int)day;
        return closeHour[d] > openHour[d];
    }

    public int GetOpenHour(DayOfWeek day)
    {
        return openHour[(int)day];
    }

    public int GetCloseHour(DayOfWeek day)
    {
        return closeHour[(int)day];
    }

    // dayNumber: 1 = Monday ... 7 = Sunday. Use 0 and 0 for closed.
    public void SetHours(int dayNumber, int open, int close)
    {
        int d = dayNumber % 7;
        openHour[d] = open;
        closeHour[d] = close;
        SaveSchedule();
    }

    public void ViewSchedule()
    {
        Console.WriteLine("No.".PadRight(6) + "Day".PadRight(12) + "Doctor Available Time");
        Console.WriteLine(new string('-', 50));

        for (int n = 1; n <= 7; n++)
        {
            int d = n % 7;
            string hours = "Closed";
            if (closeHour[d] > openHour[d])
            {
                hours = FormatHour(openHour[d]) + " - " + FormatHour(closeHour[d]);
            }

            Console.WriteLine(n.ToString().PadRight(6) + ((DayOfWeek)d).ToString().PadRight(12) + hours);
        }
    }

    // ---------- FILE HANDLING ----------
    public void LoadData()
    {
        if (!File.Exists(scheduleFile))
        {
            SaveSchedule();
            return;
        }

        try
        {
            using (StreamReader reader = File.OpenText(scheduleFile))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 3)
                    {
                        int d = Convert.ToInt32(parts[0]);
                        if (d >= 0 && d <= 6)
                        {
                            openHour[d] = Convert.ToInt32(parts[1]);
                            closeHour[d] = Convert.ToInt32(parts[2]);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to read the file. " + ex.Message);
        }
    }

    // rewrites the whole schedule.txt: Day|OpenHour|CloseHour
    private void SaveSchedule()
    {
        try
        {
            using (StreamWriter writer = File.CreateText(scheduleFile))
            {
                for (int d = 0; d <= 6; d++)
                {
                    writer.WriteLine(d + "|" + openHour[d] + "|" + closeHour[d]);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }
}

// ===================== ACCOUNT MANAGER =====================
class AccountManager
{
    private List<User> users = new List<User>();
    private string userFile = "users.txt";

    public User FindUser(string username)
    {
        foreach (User u in users)
        {
            if (u.Username.ToLower() == username.ToLower())
            {
                return u;
            }
        }
        return null;
    }

    // returns the user if the username and password are correct, otherwise null
    public User Login(string username, string password)
    {
        User u = FindUser(username);
        if (u != null && u.Password == password)
        {
            return u;
        }
        return null;
    }

    public bool IsCustomer(string username)
    {
        User u = FindUser(username);
        return u != null && u.GetRole() == "Customer";
    }

    public bool AddUser(User u)
    {
        if (FindUser(u.Username) != null)
        {
            return false;
        }
        users.Add(u);
        AppendUser(u);
        return true;
    }

    public void ViewUsers()
    {
        Console.WriteLine("Username".PadRight(16) + "Full Name".PadRight(26) + "Role");
        Console.WriteLine(new string('-', 52));
        foreach (User u in users)
        {
            Console.WriteLine(u.Username.PadRight(16) + u.FullName.PadRight(26) + u.GetRole());
        }
    }

    // ---------- FILE HANDLING ----------
    public void LoadData()
    {
        try
        {
            if (File.Exists(userFile))
            {
                using (StreamReader reader = File.OpenText(userFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 4)
                        {
                            if (parts[0] == "Admin")
                            {
                                users.Add(new Admin(parts[1], parts[2], parts[3]));
                            }
                            else if (parts[0] == "Staff")
                            {
                                users.Add(new Staff(parts[1], parts[2], parts[3]));
                            }
                            else
                            {
                                users.Add(new Customer(parts[1], parts[2], parts[3]));
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to read the file. " + ex.Message);
        }

        // first run: create the default accounts
        if (users.Count == 0)
        {
            AddUser(new Admin("admin", "admin123", "Dr. Admin (Vet)"));
            AddUser(new Staff("staff", "staff123", "Default Staff"));
            Console.WriteLine("Default accounts created:");
            Console.WriteLine("  Admin -> username: admin, password: admin123");
            Console.WriteLine("  Staff -> username: staff, password: staff123");
        }
    }

    private void AppendUser(User u)
    {
        try
        {
            using (StreamWriter writer = File.AppendText(userFile))
            {
                writer.WriteLine(u.ToFileLine());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }
}

// ===================== PET MANAGER =====================
class PetManager
{
    private List<Pet> pets = new List<Pet>();
    private List<VaccineRecord> records = new List<VaccineRecord>();

    private string petFile = "pets.txt";
    private string recordFile = "vaccines.txt";

    // ---------- FILE HANDLING ----------

    // READ: loads pets.txt and vaccines.txt when the program starts
    public void LoadData()
    {
        try
        {
            if (File.Exists(petFile))
            {
                using (StreamReader reader = File.OpenText(petFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 5)
                        {
                            DateTime birth = DateTime.ParseExact(parts[4], "yyyy-MM-dd", null);
                            if (parts[0] == "Dog")
                            {
                                pets.Add(new Dog(parts[1], parts[2], parts[3], birth));
                            }
                            else
                            {
                                pets.Add(new Cat(parts[1], parts[2], parts[3], birth));
                            }
                        }
                    }
                }
            }

            if (File.Exists(recordFile))
            {
                using (StreamReader reader = File.OpenText(recordFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 3)
                        {
                            Pet p = FindPet(parts[0]);
                            if (p != null)
                            {
                                DateTime given = DateTime.ParseExact(parts[2], "yyyy-MM-dd", null);
                                records.Add(new VaccineRecord(p.PetId, parts[1], given, p.GetInterval()));
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to read the file. " + ex.Message);
        }
    }

    // adds one new line at the end of pets.txt (Append mode)
    private void AppendPet(Pet p)
    {
        try
        {
            using (StreamWriter writer = File.AppendText(petFile))
            {
                writer.WriteLine(p.ToFileLine());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }

    // adds one new line at the end of vaccines.txt (Append mode)
    private void AppendRecord(VaccineRecord r)
    {
        try
        {
            using (StreamWriter writer = File.AppendText(recordFile))
            {
                writer.WriteLine(r.ToFileLine());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }

    // rewrites the whole pets.txt from the list (used after update or delete)
    private void SavePets()
    {
        try
        {
            using (StreamWriter writer = File.CreateText(petFile))
            {
                foreach (Pet p in pets)
                {
                    writer.WriteLine(p.ToFileLine());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }

    // rewrites the whole vaccines.txt from the list (used after delete)
    private void SaveRecords()
    {
        try
        {
            using (StreamWriter writer = File.CreateText(recordFile))
            {
                foreach (VaccineRecord r in records)
                {
                    writer.WriteLine(r.ToFileLine());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }

    // ---------- PETS ----------
    public Pet FindPet(string id)
    {
        foreach (Pet p in pets)
        {
            if (p.PetId.ToLower() == id.ToLower())
            {
                return p;
            }
        }
        return null;
    }

    public bool AddPet(Pet p)
    {
        if (FindPet(p.PetId) != null)
        {
            return false;
        }
        pets.Add(p);
        AppendPet(p);
        return true;
    }

    // true if this record is the newest one for that vaccine of that pet
    private bool IsLatest(VaccineRecord r)
    {
        foreach (VaccineRecord other in records)
        {
            if (other.PetId == r.PetId && other.VaccineName.ToLower() == r.VaccineName.ToLower()
                && other.DateGiven > r.DateGiven)
            {
                return false;
            }
        }
        return true;
    }

    // Overdue / Due Soon / Up to date based on the days left
    private string GetStatusOfRecord(VaccineRecord r)
    {
        int daysLeft = (r.NextDueDate.Date - DateTime.Today).Days;

        if (daysLeft < 0)
        {
            return "Overdue";
        }
        else if (daysLeft <= 7)
        {
            return "Due Soon";
        }
        return "Up to date";
    }

    public string GetStatus(Pet p)
    {
        bool hasRecord = false;
        bool overdue = false;
        bool dueSoon = false;

        foreach (VaccineRecord r in records)
        {
            if (r.PetId == p.PetId && IsLatest(r))
            {
                hasRecord = true;
                string s = GetStatusOfRecord(r);
                if (s == "Overdue")
                {
                    overdue = true;
                }
                else if (s == "Due Soon")
                {
                    dueSoon = true;
                }
            }
        }

        if (!hasRecord)
        {
            return "No vaccine yet";
        }
        if (overdue)
        {
            return "Overdue";
        }
        if (dueSoon)
        {
            return "Due Soon";
        }
        return "Up to date";
    }

    private void PrintPetHeader()
    {
        Console.WriteLine("ID".PadRight(8) + "Name".PadRight(14) + "Species".PadRight(10) + "Owner".PadRight(14) + "Status");
        Console.WriteLine(new string('-', 62));
    }

    private void PrintPetRow(Pet p)
    {
        Console.WriteLine(p.PetId.PadRight(8) + p.Name.PadRight(14) + p.GetSpecies().PadRight(10)
                          + p.Owner.PadRight(14) + GetStatus(p));
    }

    // ownerFilter = "" shows all pets, otherwise only the pets of that customer
    public void ViewPets(string ownerFilter)
    {
        bool found = false;
        PrintPetHeader();

        foreach (Pet p in pets)
        {
            if (ownerFilter == "" || p.Owner.ToLower() == ownerFilter.ToLower())
            {
                PrintPetRow(p);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No pets found.");
        }
    }

    public void SearchPet(string keyword)
    {
        bool found = false;
        keyword = keyword.ToLower();
        PrintPetHeader();

        foreach (Pet p in pets)
        {
            if (p.PetId.ToLower() == keyword || p.Name.ToLower().Contains(keyword)
                || p.Owner.ToLower().Contains(keyword))
            {
                PrintPetRow(p);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Pet not found.");
        }
    }

    public bool RecordVaccination(string id, string vaccineName, DateTime dateGiven)
    {
        Pet p = FindPet(id);
        if (p == null)
        {
            return false;
        }

        // the pet's species decides the interval (polymorphism)
        VaccineRecord r = new VaccineRecord(p.PetId, vaccineName, dateGiven, p.GetInterval());
        records.Add(r);
        AppendRecord(r);
        Console.WriteLine("Vaccination recorded.");
        Console.WriteLine("Next due date: " + r.NextDueDate.ToString("yyyy-MM-dd"));
        return true;
    }

    public void ViewHistory(string id)
    {
        Pet p = FindPet(id);
        if (p == null)
        {
            Console.WriteLine("Pet not found.");
            return;
        }

        Console.WriteLine("Vaccination history of " + p.Name + " (" + p.GetSpecies() + "):");
        Console.WriteLine("Vaccine".PadRight(12) + "Date Given".PadRight(14) + "Next Due");
        Console.WriteLine(new string('-', 38));

        bool found = false;
        foreach (VaccineRecord r in records)
        {
            if (r.PetId == p.PetId)
            {
                Console.WriteLine(r.VaccineName.PadRight(12) + r.DateGiven.ToString("yyyy-MM-dd").PadRight(14)
                                  + r.NextDueDate.ToString("yyyy-MM-dd"));
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No vaccination records yet.");
        }
    }

    public void DueReport()
    {
        Console.WriteLine("===== DUE AND OVERDUE REPORT =====");

        bool anyOverdue = false;
        bool anyDueSoon = false;

        Console.WriteLine("OVERDUE");
        foreach (VaccineRecord r in records)
        {
            if (IsLatest(r) && GetStatusOfRecord(r) == "Overdue")
            {
                Pet p = FindPet(r.PetId);
                int daysOver = (DateTime.Today - r.NextDueDate.Date).Days;
                Console.WriteLine(p.PetId + "  " + p.Name + " (owner: " + p.Owner + ")  " + r.VaccineName + "  Due: "
                                  + r.NextDueDate.ToString("yyyy-MM-dd") + "  (" + daysOver + " days overdue)");
                anyOverdue = true;
            }
        }
        if (!anyOverdue)
        {
            Console.WriteLine("None");
        }

        Console.WriteLine();
        Console.WriteLine("DUE SOON (within 7 days)");
        foreach (VaccineRecord r in records)
        {
            if (IsLatest(r) && GetStatusOfRecord(r) == "Due Soon")
            {
                Pet p = FindPet(r.PetId);
                int daysLeft = (r.NextDueDate.Date - DateTime.Today).Days;
                Console.WriteLine(p.PetId + "  " + p.Name + " (owner: " + p.Owner + ")  " + r.VaccineName + "  Due: "
                                  + r.NextDueDate.ToString("yyyy-MM-dd") + "  (" + daysLeft + " days left)");
                anyDueSoon = true;
            }
        }
        if (!anyDueSoon)
        {
            Console.WriteLine("None");
        }
    }

    public bool UpdatePet(string id, string newName, string newOwner)
    {
        Pet p = FindPet(id);
        if (p == null)
        {
            return false;
        }

        if (newName != "")
        {
            p.Name = newName;
        }
        if (newOwner != "")
        {
            p.Owner = newOwner;
        }
        SavePets();
        return true;
    }

    public bool DeletePet(string id)
    {
        Pet p = FindPet(id);
        if (p == null)
        {
            return false;
        }

        // remove the pet's vaccination records too
        for (int i = records.Count - 1; i >= 0; i--)
        {
            if (records[i].PetId == p.PetId)
            {
                records.RemoveAt(i);
            }
        }
        pets.Remove(p);
        SavePets();
        SaveRecords();
        return true;
    }
}

// ===================== INVENTORY MANAGER =====================
class InventoryManager
{
    public static string[] Categories = new string[]
    {
        "Vaccine and Medical Supplies",
        "Grooming Supplies",
        "Consultation Equipment",
        "Spaying and Neutering Supplies",
        "General Clinic Supplies"
    };

    private List<InventoryItem> items = new List<InventoryItem>();
    private string inventoryFile = "inventory.txt";

    public int ItemCount()
    {
        return items.Count;
    }

    public InventoryItem FindItem(string name)
    {
        foreach (InventoryItem i in items)
        {
            if (i.Name.ToLower() == name.ToLower())
            {
                return i;
            }
        }
        return null;
    }

    public void ViewInventory()
    {
        Console.WriteLine("No.".PadRight(5) + "Item".PadRight(18) + "Category".PadRight(32) + "Stock".PadRight(7)
                          + "Unit".PadRight(8) + "Used/service".PadRight(14) + "Status");
        Console.WriteLine(new string('-', 96));

        int number = 1;
        foreach (InventoryItem i in items)
        {
            string used = "-";
            if (i.UsedPerService > 0)
            {
                used = i.UsedPerService.ToString();
            }

            string status = "OK";
            if (i.IsLow())
            {
                status = "LOW STOCK";
            }

            Console.WriteLine(number.ToString().PadRight(5) + i.Name.PadRight(18) + i.Category.PadRight(32)
                              + i.Quantity.ToString().PadRight(7) + i.Unit.PadRight(8) + used.PadRight(14) + status);
            number++;
        }
    }

    // true only if every item used for that service has enough stock
    public bool HasEnoughFor(string serviceName)
    {
        foreach (InventoryItem i in items)
        {
            if (i.IsUsedFor(serviceName) && i.Quantity < i.UsedPerService)
            {
                return false;
            }
        }
        return true;
    }

    // takes out the items used for one service
    public void UseFor(string serviceName)
    {
        foreach (InventoryItem i in items)
        {
            if (i.IsUsedFor(serviceName))
            {
                i.Quantity = i.Quantity - i.UsedPerService;
            }
        }
        SaveInventory();
    }

    public void CheckLowStock()
    {
        foreach (InventoryItem i in items)
        {
            if (i.IsLow())
            {
                Console.WriteLine("Warning: low stock for " + i.Name + " (" + i.Quantity + " " + i.Unit + " left).");
            }
        }
    }

    public bool Restock(int number, int amount)
    {
        if (number < 1 || number > items.Count)
        {
            return false;
        }

        items[number - 1].Quantity = items[number - 1].Quantity + amount;
        SaveInventory();
        return true;
    }

    public bool AddItem(InventoryItem item)
    {
        if (FindItem(item.Name) != null)
        {
            return false;
        }

        items.Add(item);
        AppendItem(item);
        return true;
    }

    // ---------- FILE HANDLING ----------
    public void LoadData()
    {
        try
        {
            if (File.Exists(inventoryFile))
            {
                using (StreamReader reader = File.OpenText(inventoryFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 5)
                        {
                            items.Add(new InventoryItem(parts[0], parts[1], Convert.ToInt32(parts[2]), parts[3], Convert.ToInt32(parts[4])));
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to read the file. " + ex.Message);
        }

        // first run: starting stock (sample values, you can change them)
        if (items.Count == 0)
        {
            string c1 = Categories[0];
            items.Add(new InventoryItem("Rabies Vaccine", c1, 20, "vials", 1));
            items.Add(new InventoryItem("Syringe", c1, 50, "pcs", 1));
            items.Add(new InventoryItem("Cotton Balls", c1, 100, "pcs", 2));
            items.Add(new InventoryItem("Alcohol", c1, 500, "ml", 5));
            items.Add(new InventoryItem("Gloves", c1, 100, "pcs", 2));

            string c2 = Categories[1];
            items.Add(new InventoryItem("Pet Shampoo", c2, 3000, "ml", 100));
            items.Add(new InventoryItem("Nail Clipper", c2, 5, "pcs", 0));
            items.Add(new InventoryItem("Pet Brush", c2, 5, "pcs", 0));

            string c3 = Categories[2];
            items.Add(new InventoryItem("Stethoscope", c3, 3, "pcs", 0));
            items.Add(new InventoryItem("Thermometer", c3, 5, "pcs", 0));
            items.Add(new InventoryItem("Weighing Scale", c3, 2, "pcs", 0));

            string c4 = Categories[3];
            items.Add(new InventoryItem("Anesthesia", c4, 30, "vials", 1));
            items.Add(new InventoryItem("Suture Thread", c4, 40, "pcs", 1));
            items.Add(new InventoryItem("Surgical Blade", c4, 40, "pcs", 1));
            items.Add(new InventoryItem("Gauze", c4, 200, "pcs", 5));
            items.Add(new InventoryItem("Surgical Gloves", c4, 100, "pcs", 2));

            string c5 = Categories[4];
            items.Add(new InventoryItem("Disinfectant", c5, 2000, "ml", 20));
            items.Add(new InventoryItem("Face Masks", c5, 100, "pcs", 1));
            items.Add(new InventoryItem("Trash Bags", c5, 100, "pcs", 1));

            SaveInventory();
        }
    }

    // adds one new line at the end of inventory.txt (Append mode)
    private void AppendItem(InventoryItem item)
    {
        try
        {
            using (StreamWriter writer = File.AppendText(inventoryFile))
            {
                writer.WriteLine(item.ToFileLine());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }

    // rewrites the whole inventory.txt
    private void SaveInventory()
    {
        try
        {
            using (StreamWriter writer = File.CreateText(inventoryFile))
            {
                foreach (InventoryItem i in items)
                {
                    writer.WriteLine(i.ToFileLine());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }
}

// ===================== SERVICE MANAGER =====================
class ServiceManager
{
    private List<Service> services = new List<Service>();
    private string serviceFile = "services.txt";

    public int ServiceCount()
    {
        return services.Count;
    }

    // number starts at 1
    public Service GetService(int number)
    {
        return services[number - 1];
    }

    public Service FindService(string name)
    {
        foreach (Service s in services)
        {
            if (s.Name.ToLower() == name.ToLower())
            {
                return s;
            }
        }
        return null;
    }

    public bool AddService(Service s)
    {
        if (FindService(s.Name) != null)
        {
            return false;
        }

        services.Add(s);
        AppendService(s);
        return true;
    }

    public void ViewServices()
    {
        Console.WriteLine("No.".PadRight(5) + "Service".PadRight(26) + "Price".PadRight(16) + "Payment Rule");
        Console.WriteLine(new string('-', 75));

        int number = 1;
        foreach (Service s in services)
        {
            Console.WriteLine(number.ToString().PadRight(5) + s.Name.PadRight(26) + Service.Peso(s.Price).PadRight(16)
                              + s.GetPaymentRule());
            number++;
        }
    }

    // ---------- FILE HANDLING ----------
    public void LoadData()
    {
        try
        {
            if (File.Exists(serviceFile))
            {
                using (StreamReader reader = File.OpenText(serviceFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 4)
                        {
                            double price = double.Parse(parts[2], CultureInfo.InvariantCulture);
                            bool isVaccine = parts[3] == "True";

                            if (parts[0] == "Full")
                            {
                                services.Add(new FullPaymentService(parts[1], price, isVaccine));
                            }
                            else if (parts[0] == "Later")
                            {
                                services.Add(new PayUponService(parts[1], price, isVaccine));
                            }
                            else
                            {
                                services.Add(new DownPaymentService(parts[1], price, isVaccine));
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to read the file. " + ex.Message);
        }

        // first run: the starting services (sample prices, you can change them)
        if (services.Count == 0)
        {
            services.Add(new FullPaymentService("Rabies Vaccination", 350, true));
            services.Add(new FullPaymentService("Pet Grooming", 500, false));
            services.Add(new PayUponService("Pet Consultation", 300, false));
            services.Add(new DownPaymentService("Spaying and Neutering", 3000, false));
            SaveServices();
        }
    }

    // adds one new line at the end of services.txt (Append mode)
    private void AppendService(Service s)
    {
        try
        {
            using (StreamWriter writer = File.AppendText(serviceFile))
            {
                writer.WriteLine(s.ToFileLine());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }

    // rewrites the whole services.txt
    private void SaveServices()
    {
        try
        {
            using (StreamWriter writer = File.CreateText(serviceFile))
            {
                foreach (Service s in services)
                {
                    writer.WriteLine(s.ToFileLine());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }
}

// ===================== BOOKING MANAGER =====================
class BookingManager
{
    private List<Booking> bookings = new List<Booking>();
    private DoctorSchedule schedule;
    private string bookingFile = "bookings.txt";

    public BookingManager(DoctorSchedule schedule)
    {
        this.schedule = schedule;
    }

    public Booking FindBooking(string bookingNo)
    {
        foreach (Booking b in bookings)
        {
            if (b.BookingNo.ToLower() == bookingNo.ToLower())
            {
                return b;
            }
        }
        return null;
    }

    public string NextBookingNo()
    {
        return "B" + (bookings.Count + 1).ToString("0000");
    }

    // a time slot is free if there is no active booking at the same date and hour
    public bool IsSlotFree(DateTime date, int hour)
    {
        foreach (Booking b in bookings)
        {
            if (!b.IsCancelled && b.BookingDate.Date == date.Date && b.Hour == hour)
            {
                return false;
            }
        }
        return true;
    }

    // the free hours of one day (each slot is 1 hour)
    public List<int> GetFreeHours(DateTime date)
    {
        List<int> free = new List<int>();

        if (!schedule.IsOpen(date.DayOfWeek))
        {
            return free;
        }

        for (int h = schedule.GetOpenHour(date.DayOfWeek); h < schedule.GetCloseHour(date.DayOfWeek); h++)
        {
            bool alreadyPast = date.Date == DateTime.Today && h <= DateTime.Now.Hour;
            if (!alreadyPast && IsSlotFree(date, h))
            {
                free.Add(h);
            }
        }
        return free;
    }

    // the available time of the whole week (today and the next 6 days)
    public void ViewAvailableWeek()
    {
        Console.WriteLine("No.".PadRight(5) + "Date".PadRight(13) + "Day".PadRight(11) + "Available Time");
        Console.WriteLine(new string('-', 90));

        for (int i = 0; i < 7; i++)
        {
            DateTime d = DateTime.Today.AddDays(i);
            string times = "";

            if (!schedule.IsOpen(d.DayOfWeek))
            {
                times = "Closed";
            }
            else
            {
                List<int> free = GetFreeHours(d);
                if (free.Count == 0)
                {
                    times = "Fully booked";
                }
                else
                {
                    foreach (int h in free)
                    {
                        if (times != "")
                        {
                            times = times + ", ";
                        }
                        times = times + DoctorSchedule.FormatHour(h);
                    }
                }
            }

            Console.WriteLine((i + 1).ToString().PadRight(5) + d.ToString("yyyy-MM-dd").PadRight(13)
                              + d.DayOfWeek.ToString().PadRight(11) + times);
        }
    }

    public void AddBooking(Booking b)
    {
        bookings.Add(b);
        AppendBooking(b);
    }

    // call this after a payment, a cancel or a completed service
    public void SaveChanges()
    {
        SaveBookings();
    }

    // customerFilter = "" shows all bookings
    public void ViewBookings(string customerFilter)
    {
        Console.WriteLine("Booking No".PadRight(10) + "Date and Time".PadRight(20) + "Customer".PadRight(11)
                          + "Pet".PadRight(10) + "Service".PadRight(23) + "Total".PadRight(13)
                          + "Paid".PadRight(13) + "Payment Status".PadRight(15) + "Done");
        Console.WriteLine(new string('-', 118));

        bool found = false;
        foreach (Booking b in bookings)
        {
            if (customerFilter == "" || b.CustomerUsername.ToLower() == customerFilter.ToLower())
            {
                string done = "No";
                if (b.IsCompleted)
                {
                    done = "Yes";
                }

                Console.WriteLine(b.BookingNo.PadRight(10) + (b.BookingDate.ToString("yyyy-MM-dd") + " " + b.GetTimeText()).PadRight(20)
                                  + b.CustomerUsername.PadRight(11) + b.PetName.PadRight(10) + b.ServiceName.PadRight(23)
                                  + Service.Peso(b.TotalPrice).PadRight(13) + Service.Peso(b.AmountPaid).PadRight(13)
                                  + b.GetPaymentStatus().PadRight(15) + done);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No bookings found.");
        }
    }

    // number of completed services of one service in one year (read from the saved bookings)
    public int CountBookings(string serviceName, int year)
    {
        int count = 0;
        foreach (Booking b in bookings)
        {
            if (b.IsCompleted && !b.IsCancelled && b.ServiceName.ToLower() == serviceName.ToLower()
                && b.BookingDate.Year == year)
            {
                count++;
            }
        }
        return count;
    }

    // ---------- FILE HANDLING ----------
    public void LoadData()
    {
        try
        {
            if (File.Exists(bookingFile))
            {
                using (StreamReader reader = File.OpenText(bookingFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 11)
                        {
                            DateTime date = DateTime.ParseExact(parts[5], "yyyy-MM-dd", null);
                            Booking b = new Booking(parts[0], parts[1], parts[2], parts[3], parts[4], date,
                                                    Convert.ToInt32(parts[6]), double.Parse(parts[7], CultureInfo.InvariantCulture));
                            b.Load(double.Parse(parts[8], CultureInfo.InvariantCulture), parts[9] == "1", parts[10] == "1");
                            bookings.Add(b);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to read the file. " + ex.Message);
        }
    }

    // adds one new line at the end of bookings.txt (Append mode)
    private void AppendBooking(Booking b)
    {
        try
        {
            using (StreamWriter writer = File.AppendText(bookingFile))
            {
                writer.WriteLine(b.ToFileLine());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }

    // rewrites the whole bookings.txt
    private void SaveBookings()
    {
        try
        {
            using (StreamWriter writer = File.CreateText(bookingFile))
            {
                foreach (Booking b in bookings)
                {
                    writer.WriteLine(b.ToFileLine());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }
}

// ===================== SALES MANAGER =====================
class SalesManager
{
    private List<Receipt> receipts = new List<Receipt>();
    private string receiptFile = "receipts.txt";

    public string NextReceiptNo()
    {
        return "R" + (receipts.Count + 1).ToString("0000");
    }

    public void AddReceipt(Receipt r)
    {
        receipts.Add(r);
        AppendReceipt(r);
    }

    // customerFilter = "" means any customer
    public Receipt FindReceipt(string receiptNo, string customerFilter)
    {
        foreach (Receipt r in receipts)
        {
            if (r.ReceiptNo.ToLower() == receiptNo.ToLower()
                && (customerFilter == "" || r.CustomerUsername.ToLower() == customerFilter.ToLower()))
            {
                return r;
            }
        }
        return null;
    }

    public void ViewReceipts(string customerFilter)
    {
        Console.WriteLine("Receipt No".PadRight(12) + "Date".PadRight(18) + "Customer".PadRight(12) + "Pet".PadRight(11)
                          + "Service".PadRight(24) + "Payment".PadRight(22) + "Amount");
        Console.WriteLine(new string('-', 115));

        bool found = false;
        foreach (Receipt r in receipts)
        {
            if (customerFilter == "" || r.CustomerUsername.ToLower() == customerFilter.ToLower())
            {
                Console.WriteLine(r.ReceiptNo.PadRight(12) + r.DateIssued.ToString("yyyy-MM-dd HH:mm").PadRight(18)
                                  + r.CustomerUsername.PadRight(12) + r.PetName.PadRight(11) + r.ServiceName.PadRight(24)
                                  + r.Description.PadRight(22) + Service.Peso(r.Amount));
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No receipts found.");
        }
    }

    // mode = "daily", "monthly" or "yearly"
    // key = "yyyy-MM-dd", "yyyy-MM" or "yyyy"
    public void SalesReport(string title, string mode, string key)
    {
        Console.WriteLine("===== " + title + " =====");

        string format = "yyyy-MM-dd";
        if (mode == "monthly")
        {
            format = "yyyy-MM";
        }
        else if (mode == "yearly")
        {
            format = "yyyy";
        }

        Console.WriteLine("Receipt No".PadRight(12) + "Date".PadRight(18) + "Customer".PadRight(12) + "Service".PadRight(24)
                          + "Payment".PadRight(22) + "Amount");
        Console.WriteLine(new string('-', 100));

        int count = 0;
        double total = 0;
        List<string> serviceNames = new List<string>();

        foreach (Receipt r in receipts)
        {
            if (r.DateIssued.ToString(format, CultureInfo.InvariantCulture) == key)
            {
                Console.WriteLine(r.ReceiptNo.PadRight(12) + r.DateIssued.ToString("yyyy-MM-dd HH:mm").PadRight(18)
                                  + r.CustomerUsername.PadRight(12) + r.ServiceName.PadRight(24)
                                  + r.Description.PadRight(22) + Service.Peso(r.Amount));
                count++;
                total = total + r.Amount;

                if (!serviceNames.Contains(r.ServiceName))
                {
                    serviceNames.Add(r.ServiceName);
                }
            }
        }

        if (count == 0)
        {
            Console.WriteLine("No sales found.");
            return;
        }

        Console.WriteLine(new string('-', 100));
        Console.WriteLine("Number of receipts: " + count);
        Console.WriteLine();
        Console.WriteLine("Sales by service:");

        foreach (string name in serviceNames)
        {
            int qty = 0;
            double amount = 0;

            foreach (Receipt r in receipts)
            {
                if (r.DateIssued.ToString(format, CultureInfo.InvariantCulture) == key && r.ServiceName == name)
                {
                    qty++;
                    amount = amount + r.Amount;
                }
            }

            Console.WriteLine("  " + name.PadRight(26) + (qty + " payment(s)").PadRight(16) + Service.Peso(amount));
        }

        Console.WriteLine();
        Console.WriteLine("TOTAL SALES: " + Service.Peso(total));
    }

    // ---------- FILE HANDLING ----------
    public void LoadData()
    {
        try
        {
            if (File.Exists(receiptFile))
            {
                using (StreamReader reader = File.OpenText(receiptFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length == 12)
                        {
                            DateTime date = DateTime.ParseExact(parts[1], "yyyy-MM-dd HH:mm", null);
                            receipts.Add(new Receipt(parts[0], date, parts[2], parts[3], parts[4], parts[5], parts[6], parts[7],
                                                     double.Parse(parts[8], CultureInfo.InvariantCulture),
                                                     double.Parse(parts[9], CultureInfo.InvariantCulture),
                                                     double.Parse(parts[10], CultureInfo.InvariantCulture), parts[11]));
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to read the file. " + ex.Message);
        }
    }

    // adds one new line at the end of receipts.txt (Append mode)
    private void AppendReceipt(Receipt r)
    {
        try
        {
            using (StreamWriter writer = File.AppendText(receiptFile))
            {
                writer.WriteLine(r.ToFileLine());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to write to the file. " + ex.Message);
        }
    }
}

// ===================== MAIN PROGRAM =====================
class Program
{
    static AccountManager accounts = new AccountManager();
    static PetManager petManager = new PetManager();
    static InventoryManager inventory = new InventoryManager();
    static ServiceManager serviceManager = new ServiceManager();
    static DoctorSchedule schedule = new DoctorSchedule();
    static BookingManager bookings = new BookingManager(schedule);
    static SalesManager sales = new SalesManager();

    // ---------- INPUT HELPERS ----------
    static string Input()
    {
        string text = Console.ReadLine();
        if (text == null)
        {
            return "";
        }
        return text.Trim();
    }

    static string ReadText(string prompt)
    {
        string text = "";
        while (text == "")
        {
            Console.Write(prompt);
            text = Input();

            if (text == "")
            {
                Console.WriteLine("This cannot be empty. Please try again.");
            }
            else if (text.Contains("|"))
            {
                Console.WriteLine("The character | is not allowed. Please try again.");
                text = "";
            }
        }
        return text;
    }

    static DateTime ReadDate(string prompt)
    {
        DateTime date;
        while (true)
        {
            Console.Write(prompt);
            string input = Input();
            if (DateTime.TryParseExact(input, "yyyy-MM-dd", null, DateTimeStyles.None, out date))
            {
                if (date > DateTime.Today)
                {
                    Console.WriteLine("Date cannot be in the future. Please try again.");
                }
                else
                {
                    return date;
                }
            }
            else
            {
                Console.WriteLine("Invalid date format. Please try again.");
            }
        }
    }

    static int ReadNumber(string prompt, int min, int max)
    {
        int number;
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Input(), out number) && number >= min && number <= max)
            {
                return number;
            }
            Console.WriteLine("Please enter a number from " + min + " to " + max + ".");
        }
    }

    static string ReadYesNo(string prompt)
    {
        string answer = "";
        while (answer != "y" && answer != "n")
        {
            Console.Write(prompt);
            answer = Input().ToLower();
        }
        return answer;
    }

    // asks for a password and shows * for each character typed
    static string ReadPassword(string prompt)
    {
        string password = "";
        while (password == "")
        {
            Console.Write(prompt);
            ConsoleKeyInfo key = Console.ReadKey(true);   // true = do not show the key

            while (key.Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");           // erase one *
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password = password + key.KeyChar;
                    Console.Write("*");
                }
                key = Console.ReadKey(true);
            }
            Console.WriteLine();

            password = password.Trim();

            if (password == "")
            {
                Console.WriteLine("This cannot be empty. Please try again.");
            }
            else if (password.Contains("|"))
            {
                Console.WriteLine("The character | is not allowed. Please try again.");
                password = "";
            }
        }
        return password;
    }

    // ---------- LOGIN AND REGISTER ----------
    static void RegisterCustomer()
    {
        Console.WriteLine("===== REGISTER AS CUSTOMER =====");
        string username = ReadText("Enter Username: ");
        string password = ReadPassword("Enter Password: ");
        string fullName = ReadText("Enter Full Name: ");

        if (accounts.AddUser(new Customer(username, password, fullName)))
        {
            Console.WriteLine("Account created. You can now log in.");
        }
        else
        {
            Console.WriteLine("Username is already taken.");
        }
    }

    static void Login()
    {
        Console.WriteLine("=================");
        Console.WriteLine("===== LOGIN =====");
        Console.WriteLine("=================");
        string username = ReadText("Username: ");
        string password = ReadPassword("Password: ");

        User user = accounts.Login(username, password);
        if (user == null)
        {
            Console.WriteLine("Invalid username or password.");
            return;
        }

        Console.WriteLine("Welcome, " + user.FullName + " (" + user.GetRole() + ")");

        // each role has its own dashboard
        if (user.GetRole() == "Admin")
        {
            ShowAdminDashboard(user);
        }
        else if (user.GetRole() == "Staff")
        {
            ShowStaffDashboard(user);
        }
        else
        {
            ShowCustomerDashboard(user);
        }

        Console.WriteLine("You have been logged out.");
    }

    // ---------- PET FUNCTIONS ----------
    static void AddPet(User user)
    {
        string owner;

        if (user.GetRole() == "Customer")
        {
            owner = user.Username;
        }
        else
        {
            owner = ReadText("Enter Customer Username (owner): ");
            if (!accounts.IsCustomer(owner))
            {
                Console.WriteLine("Customer account not found. Ask the customer to register first.");
                return;
            }
            owner = accounts.FindUser(owner).Username;
        }

        string id = ReadText("Enter Pet ID: ");
        string name = ReadText("Enter Pet Name: ");

        string species = "";
        while (species != "dog" && species != "cat")
        {
            species = ReadText("Enter Species [Dog/Cat]: ").ToLower();
            if (species != "dog" && species != "cat")
            {
                Console.WriteLine("Please enter Dog or Cat only.");
            }
        }

        DateTime birth = ReadDate("Enter Birth Date (yyyy-mm-dd): ");

        Pet p;
        if (species == "dog")
        {
            p = new Dog(id, name, owner, birth);
        }
        else
        {
            p = new Cat(id, name, owner, birth);
        }

        if (petManager.AddPet(p))
        {
            Console.WriteLine("Pet added successfully.");
        }
        else
        {
            Console.WriteLine("ID already exists.");
        }
    }

    static void SearchPet()
    {
        petManager.SearchPet(ReadText("Enter Pet ID, Pet Name, or Owner Username: "));
    }

    static void ViewHistory(User user)
    {
        string id = ReadText("Enter Pet ID: ");
        Pet p = petManager.FindPet(id);

        // a customer can only see the pets they own
        if (p == null || (user.GetRole() == "Customer" && p.Owner.ToLower() != user.Username.ToLower()))
        {
            Console.WriteLine("Pet not found.");
            return;
        }

        petManager.ViewHistory(id);
    }

    static void UpdatePet()
    {
        string id = ReadText("Enter Pet ID: ");
        if (petManager.FindPet(id) == null)
        {
            Console.WriteLine("Pet not found.");
            return;
        }

        Console.Write("Enter new Pet Name (press Enter to keep the same): ");
        string newName = Input();
        Console.Write("Enter new Owner username (press Enter to keep the same): ");
        string newOwner = Input();

        if (newName.Contains("|"))
        {
            Console.WriteLine("The character | is not allowed.");
            return;
        }

        if (newOwner != "")
        {
            if (!accounts.IsCustomer(newOwner))
            {
                Console.WriteLine("Customer account not found.");
                return;
            }
            newOwner = accounts.FindUser(newOwner).Username;
        }

        petManager.UpdatePet(id, newName, newOwner);
        Console.WriteLine("Pet updated.");
    }

    static void DeletePet()
    {
        string id = ReadText("Enter Pet ID: ");
        if (petManager.FindPet(id) == null)
        {
            Console.WriteLine("Pet not found.");
            return;
        }

        if (ReadYesNo("Delete this pet and its vaccination records? [y/n]: ") == "y")
        {
            petManager.DeletePet(id);
            Console.WriteLine("Pet deleted.");
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }
    }

    // ---------- SERVICES, BOOKING AND PAYMENT ----------

    // staff and admin can post (add) a new service
    static void PostService()
    {
        string name = ReadText("Enter Service Name: ");
        if (serviceManager.FindService(name) != null)
        {
            Console.WriteLine("That service already exists.");
            return;
        }

        int price = ReadNumber("Enter Price (PHP): ", 1, 1000000);

        Console.WriteLine("[1] Pay in full when booking");
        Console.WriteLine("[2] Pay upon service");
        Console.WriteLine("[3] 50% down payment, 50% balance");
        int rule = ReadNumber("Choose the payment rule: ", 1, 3);

        Service s;
        if (rule == 1)
        {
            s = new FullPaymentService(name, price, false);
        }
        else if (rule == 2)
        {
            s = new PayUponService(name, price, false);
        }
        else
        {
            s = new DownPaymentService(name, price, false);
        }

        serviceManager.AddService(s);
        Console.WriteLine("Service posted.");
    }

    // makes, saves and prints a receipt for one payment
    static void MakeReceipt(Booking b, string description, double amount, User user)
    {
        Receipt r = new Receipt(sales.NextReceiptNo(), DateTime.Now, b.CustomerUsername, b.PetId, b.PetName,
                                b.BookingNo, b.ServiceName, description, b.TotalPrice, amount, b.GetBalance(), user.Username);
        sales.AddReceipt(r);
        r.Print();
    }

    // used by the customer (own pets) and by staff or admin (any pet)
    static void BookService(User user)
    {
        string petId = ReadText("Enter Pet ID: ");
        Pet pet = petManager.FindPet(petId);

        if (pet == null || (user.GetRole() == "Customer" && pet.Owner.ToLower() != user.Username.ToLower()))
        {
            Console.WriteLine("Pet not found.");
            return;
        }

        serviceManager.ViewServices();
        int number = ReadNumber("Choose a service number: ", 1, serviceManager.ServiceCount());
        Service service = serviceManager.GetService(number);

        Console.WriteLine();
        bookings.ViewAvailableWeek();
        int dayNumber = ReadNumber("Choose a day number: ", 1, 7);
        DateTime date = DateTime.Today.AddDays(dayNumber - 1);

        List<int> freeHours = bookings.GetFreeHours(date);
        if (freeHours.Count == 0)
        {
            Console.WriteLine("No available time on that day. Please choose another day.");
            return;
        }

        for (int i = 0; i < freeHours.Count; i++)
        {
            Console.WriteLine("[" + (i + 1) + "] " + DoctorSchedule.FormatHour(freeHours[i]));
        }
        int slot = ReadNumber("Choose a time: ", 1, freeHours.Count);
        int hour = freeHours[slot - 1];

        double due = service.GetDownPayment();

        Console.WriteLine();
        Console.WriteLine("Service       : " + service.Name);
        Console.WriteLine("Date and time : " + date.ToString("yyyy-MM-dd") + " " + DoctorSchedule.FormatHour(hour));
        Console.WriteLine("Total price   : " + Service.Peso(service.Price));
        Console.WriteLine("Payment rule  : " + service.GetPaymentRule());
        Console.WriteLine("Pay now       : " + Service.Peso(due));

        if (due > 0)
        {
            if (ReadYesNo("Confirm payment of " + Service.Peso(due) + "? [y/n]: ") == "n")
            {
                Console.WriteLine("Booking cancelled. No payment was made.");
                return;
            }
        }

        Booking b = new Booking(bookings.NextBookingNo(), pet.Owner, pet.PetId, pet.Name, service.Name, date, hour, service.Price);
        b.AddPayment(due);
        bookings.AddBooking(b);

        Console.WriteLine("Booking saved. Booking No: " + b.BookingNo + " (" + b.GetPaymentStatus() + ")");

        if (due > 0)
        {
            MakeReceipt(b, service.GetBookingPaymentName(), due, user);
        }
    }

    // customers only see their own bookings
    static void ViewBookings(User user)
    {
        string filter = "";
        if (user.GetRole() == "Customer")
        {
            filter = user.Username;
        }

        bookings.ViewBookings(filter);
    }

    static void CancelBooking(User user)
    {
        string no = ReadText("Enter Booking No: ");
        Booking b = bookings.FindBooking(no);

        if (b == null || (user.GetRole() == "Customer" && b.CustomerUsername.ToLower() != user.Username.ToLower()))
        {
            Console.WriteLine("Booking not found.");
            return;
        }
        if (b.IsCancelled)
        {
            Console.WriteLine("This booking is already cancelled.");
            return;
        }
        if (b.IsCompleted)
        {
            Console.WriteLine("This service is already completed. It cannot be cancelled.");
            return;
        }

        if (ReadYesNo("Cancel this booking? [y/n]: ") == "y")
        {
            b.Cancel();
            bookings.SaveChanges();
            Console.WriteLine("Booking cancelled. Payments already made are not refunded.");
        }
        else
        {
            Console.WriteLine("Cancel stopped.");
        }
    }

    // on the day of the service: collect the balance, use the inventory, record the vaccine, print the receipt
    static void CompleteService(User user)
    {
        string no = ReadText("Enter Booking No: ");
        Booking b = bookings.FindBooking(no);

        if (b == null)
        {
            Console.WriteLine("Booking not found.");
            return;
        }
        if (b.IsCancelled)
        {
            Console.WriteLine("This booking was cancelled.");
            return;
        }
        if (b.IsCompleted)
        {
            Console.WriteLine("This service is already completed.");
            return;
        }

        Service service = serviceManager.FindService(b.ServiceName);
        if (service == null)
        {
            Console.WriteLine("Service not found.");
            return;
        }

        if (!inventory.HasEnoughFor(b.ServiceName))
        {
            Console.WriteLine("Not enough inventory for this service. Please ask the admin to restock.");
            return;
        }

        double balance = b.GetBalance();
        if (balance > 0)
        {
            Console.WriteLine("Balance to collect: " + Service.Peso(balance));
            if (ReadYesNo("Collect the payment now? [y/n]: ") == "n")
            {
                Console.WriteLine("Service not completed. The payment is needed first.");
                return;
            }

            b.AddPayment(balance);
            MakeReceipt(b, service.GetFinalPaymentName(), balance, user);
        }

        inventory.UseFor(b.ServiceName);

        // the rabies vaccination is also saved in the pet's vaccination record
        if (service.IsVaccination)
        {
            petManager.RecordVaccination(b.PetId, "Rabies", DateTime.Today);
        }

        b.Complete();
        bookings.SaveChanges();

        Console.WriteLine("Service completed.");
        inventory.CheckLowStock();
    }

    // customers only see their own receipts
    static void ViewReceipts(User user)
    {
        string filter = "";
        if (user.GetRole() == "Customer")
        {
            filter = user.Username;
        }

        sales.ViewReceipts(filter);

        Console.Write("Enter Receipt No to print it (or press Enter to skip): ");
        string no = Input();
        if (no != "")
        {
            Receipt r = sales.FindReceipt(no, filter);
            if (r == null)
            {
                Console.WriteLine("Receipt not found.");
            }
            else
            {
                r.Print();
            }
        }
    }

    // ---------- ADMIN FUNCTIONS ----------
    static void SetAvailability()
    {
        schedule.ViewSchedule();
        int number = ReadNumber("Choose a day number: ", 1, 7);

        if (ReadYesNo("Is the doctor available on this day? [y/n]: ") == "n")
        {
            schedule.SetHours(number, 0, 0);
        }
        else
        {
            int open = ReadNumber("Enter the opening hour (0-22, for example 9 = 9:00 AM): ", 0, 22);
            int close = ReadNumber("Enter the closing hour (" + (open + 1) + "-23, for example 17 = 5:00 PM): ", open + 1, 23);
            schedule.SetHours(number, open, close);
        }

        Console.WriteLine("Doctor availability updated.");
        schedule.ViewSchedule();
    }

    static void RestockInventory()
    {
        inventory.ViewInventory();
        int number = ReadNumber("Choose item number: ", 1, inventory.ItemCount());
        int amount = ReadNumber("Enter quantity to add: ", 1, 100000);
        inventory.Restock(number, amount);
        Console.WriteLine("Inventory updated.");
        inventory.ViewInventory();
    }

    static void AddInventoryItem()
    {
        string name = ReadText("Enter Item Name: ");
        if (inventory.FindItem(name) != null)
        {
            Console.WriteLine("That item already exists. Use Restock instead.");
            return;
        }

        for (int i = 0; i < InventoryManager.Categories.Length; i++)
        {
            Console.WriteLine("[" + (i + 1) + "] " + InventoryManager.Categories[i]);
        }
        int category = ReadNumber("Choose a category: ", 1, InventoryManager.Categories.Length);

        string unit = ReadText("Enter Unit (for example pcs, ml): ");
        int quantity = ReadNumber("Enter the starting quantity: ", 0, 100000);
        int used = ReadNumber("Enter the amount used per service (0 if it is equipment): ", 0, 1000);

        inventory.AddItem(new InventoryItem(name, InventoryManager.Categories[category - 1], quantity, unit, used));
        Console.WriteLine("Item added to the inventory.");
    }

    static void SalesReportMenu()
    {
        Console.WriteLine("[1] Daily Sales");
        Console.WriteLine("[2] Monthly Sales");
        Console.WriteLine("[3] Yearly Sales");
        int choice = ReadNumber("Choose a report: ", 1, 3);

        if (choice == 1)
        {
            DateTime day = ReadDate("Enter date (yyyy-mm-dd): ");
            sales.SalesReport("DAILY SALES REPORT", "daily", day.ToString("yyyy-MM-dd"));
        }
        else if (choice == 2)
        {
            int year = ReadNumber("Enter year (for example 2026): ", 2000, 2100);
            int month = ReadNumber("Enter month number (1-12): ", 1, 12);
            sales.SalesReport("MONTHLY SALES REPORT", "monthly", year + "-" + month.ToString("00"));
        }
        else
        {
            int year = ReadNumber("Enter year (for example 2026): ", 2000, 2100);
            sales.SalesReport("YEARLY SALES REPORT", "yearly", year.ToString());
        }
    }

    static void ManageAccounts()
    {
        string choice = "";
        while (choice != "3")
        {
            Console.WriteLine();
            Console.WriteLine("===========================");
            Console.WriteLine("===== MANAGE ACCOUNTS =====");
            Console.WriteLine("===========================");
            Console.WriteLine("[1] View All Accounts");
            Console.WriteLine("[2] Add Staff Account");
            Console.WriteLine("[3] Back");
            Console.Write("Choose an option: ");
            choice = Input();

            if (choice == "1")
            {
                accounts.ViewUsers();
            }
            else if (choice == "2")
            {
                string username = ReadText("Enter Staff Username: ");
                string password = ReadPassword("Enter Password: ");
                string fullName = ReadText("Enter Full Name: ");

                if (accounts.AddUser(new Staff(username, password, fullName)))
                {
                    Console.WriteLine("Staff account created.");
                }
                else
                {
                    Console.WriteLine("Username is already taken.");
                }
            }
            else if (choice != "3")
            {
                Console.WriteLine("Invalid option.");
            }
        }
    }


    // ---------- YEARLY SERVICE OVERVIEW (BAR CHART) ----------
    // Y axis = number of customers
    // X axis = services
    // One colored bar for each of the last 3 years

    static void ShowServiceOverview()
    {
        int thisYear = DateTime.Now.Year;

        int[] years = new int[3];

        for (int y = 0; y < 3; y++)
        {
            years[y] = thisYear - 2 + y;
        }

        // Colors: Blue = First Year, Green = Second Year,
        // Dark Yellow = Third Year
        ConsoleColor[] colors =
        {
        ConsoleColor.Blue,
        ConsoleColor.Green,
        ConsoleColor.DarkYellow
    };

        // Four service categories
        string[] services =
        {
        "Rabies Vaccination",
        "Pet Grooming",
        "Pet Consultation",
        "Spaying and Neutering"
    };

        // Service counts: rows = services, columns = years
        int[,] counts = new int[services.Length, 3];

        int max = 0;
        int total = 0;

        // ---------- COUNT COMPLETED BOOKINGS ----------
        for (int s = 0; s < services.Length; s++)
        {
            for (int y = 0; y < 3; y++)
            {
                int count = 0;

                switch (s)
                {
                    case 0:
                        // Rabies Vaccination
                        count += bookings.CountBookings(
                            "Rabies Vaccination", years[y]);
                        break;

                    case 1:
                        // Pet Grooming
                        count += bookings.CountBookings(
                            "Pet Grooming", years[y]);
                        count += bookings.CountBookings(
                            "Grooming", years[y]);
                        break;

                    case 2:
                        // Pet Consultation
                        count += bookings.CountBookings(
                            "Consultation", years[y]);
                        count += bookings.CountBookings(
                            "Pet Consultation", years[y]);
                        break;

                    case 3:
                        // Spaying and Neutering
                        count += bookings.CountBookings(
                            "Spaying", years[y]);
                        count += bookings.CountBookings(
                            "Neutering", years[y]);
                        count += bookings.CountBookings(
                            "Spaying and Neutering", years[y]);
                        break;
                }

                counts[s, y] = count;

                total += count;

                if (count > max)
                {
                    max = count;
                }
            }
        }

        // ---------- DISPLAY CHART HEADER ----------
        Console.WriteLine("====================================");
        Console.WriteLine("===== YEARLY SERVICES OVERVIEW =====");
        Console.WriteLine("====================================");

        Console.WriteLine(
            years[0] + " - " + years[2] +
            " | " + total + " completed service record(s)");

        Console.WriteLine(
            "Number of customers by service and year");

        Console.WriteLine();

        if (total == 0)
        {
            Console.WriteLine("No completed services found.");
            return;
        }

        // ---------- CHART HEIGHT ----------
        int top = max;

        if (top < 3)
        {
            top = 3;
        }

        int step = 1;

        if (top > 15)
        {
            step = (top + 14) / 15;
        }

        int rows = (top + step - 1) / step;

        int height = 2;

        if (rows > 8)
        {
            height = 1;
        }

        // ---------- DRAW VERTICAL BARS ----------
        for (int row = rows; row >= 1; row--)
        {
            for (int h = 0; h < height; h++)
            {
                if (h == 0)
                {
                    Console.Write(
                        (row * step).ToString().PadLeft(4) + " |");
                }
                else
                {
                    Console.Write("     |");
                }

                for (int s = 0; s < services.Length; s++)
                {
                    for (int y = 0; y < 3; y++)
                    {
                        if (counts[s, y] > (row - 1) * step)
                        {
                            Console.BackgroundColor = colors[y];
                            Console.Write("    ");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.Write("    ");
                        }

                        Console.Write(" ");
                    }

                    Console.Write("   ");
                }

                Console.WriteLine();
            }
        }

        // ---------- X AXIS ----------
        Console.WriteLine(
            "   0 +" + new string('-', 18 * services.Length));

        // ---------- SERVICE LABELS ----------
        string line1 = "      ";
        string line2 = "      ";

        for (int s = 0; s < services.Length; s++)
        {
            string name = services[s];

            string first = name;
            string second = "";

            int space = name.IndexOf(' ');

            if (space > 0)
            {
                first = name.Substring(0, space);
                second = name.Substring(space + 1);
            }

            if (first.Length > 16)
            {
                first = first.Substring(0, 16);
            }

            if (second.Length > 16)
            {
                second = second.Substring(0, 16);
            }

            line1 += first.PadRight(18);
            line2 += second.PadRight(18);
        }

        Console.WriteLine(line1);
        Console.WriteLine(line2);

        Console.WriteLine();

        // ---------- YEAR LEGEND ----------
        Console.Write("      ");

        for (int y = 0; y < 3; y++)
        {
            Console.BackgroundColor = colors[y];
            Console.Write("  ");
            Console.ResetColor();

            Console.Write(" " + years[y] + "     ");
        }

        Console.WriteLine();

        // ---------- YEARLY TOTALS ----------
        Console.WriteLine();
        Console.WriteLine("YEARLY TOTALS");

        for (int y = 0; y < 3; y++)
        {
            int yearTotal = 0;

            for (int s = 0; s < services.Length; s++)
            {
                yearTotal += counts[s, y];
            }

            Console.WriteLine(years[y] + ": " +
                              yearTotal + " services");
        }

        Console.WriteLine("------------------------------------");
        Console.WriteLine("TOTAL COMPLETED SERVICES: " + total);
        Console.WriteLine("====================================");

        if (step > 1)
        {
            Console.WriteLine("Each row = " + step + " customers.");
        }
    }


    // ---------- ADMIN DASHBOARD (can access everything) ----------
    static void ShowAdminDashboard(User user)
    {
        string choice = "";

        while (choice != "22")
        {
            Console.WriteLine();
            Console.WriteLine("=================================================");
            Console.WriteLine("============= ADMIN DASHBOARD (VET) =============");
            Console.WriteLine("=================================================");
            Console.WriteLine("=Logged in as: " + user.FullName);
            Console.WriteLine("======---------------- Pets ---------------======");
            Console.WriteLine("[1] View All Pets");
            Console.WriteLine("[2] Search Pet");
            Console.WriteLine("[3] Add Pet");
            Console.WriteLine("[4] Update Pet");
            Console.WriteLine("[5] Delete Pet");
            Console.WriteLine("[6] Vaccination History");
            Console.WriteLine("[7] Due and Overdue Report");
            Console.WriteLine();
            Console.WriteLine("======------- Services and Bookings -------======");
            Console.WriteLine("[8] Post a Service");
            Console.WriteLine("[9] View Services and Prices");
            Console.WriteLine("[10] View Doctor Availability (Whole Week)");
            Console.WriteLine("[11] Set Doctor Availability");
            Console.WriteLine("[12] New Booking");
            Console.WriteLine("[13] View Bookings and Payment Status");
            Console.WriteLine("[14] Complete Service and Collect Payment");
            Console.WriteLine("[15] Cancel Booking");
            Console.WriteLine();
            Console.WriteLine("======--------- Receipts and Sales --------======");
            Console.WriteLine("[16] Generate Receipt (View and Print)");
            Console.WriteLine("[17] Sales Report (Daily / Monthly / Yearly)");
            Console.WriteLine();
            Console.WriteLine("=======------------- Inventory ------------======");
            Console.WriteLine("[18] View Inventory");
            Console.WriteLine("[19] Restock Inventory");
            Console.WriteLine("[20] Add Inventory Item");
            Console.WriteLine();
            Console.WriteLine("=======------------- Accounts -------------======");
            Console.WriteLine("[21] Manage Accounts");
            Console.WriteLine("[22] Logout");
            Console.WriteLine();
            Console.Write("Choose an option: ");
            choice = Input();
            Console.WriteLine();

            switch (choice)
            {
                case "1": petManager.ViewPets(""); break;
                case "2": SearchPet(); break;
                case "3": AddPet(user); break;
                case "4": UpdatePet(); break;
                case "5": DeletePet(); break;
                case "6": ViewHistory(user); break;
                case "7": petManager.DueReport(); break;
                case "8": PostService(); break;
                case "9": serviceManager.ViewServices(); break;
                case "10": bookings.ViewAvailableWeek(); break;
                case "11": SetAvailability(); break;
                case "12": BookService(user); break;
                case "13": ViewBookings(user); break;
                case "14": CompleteService(user); break;
                case "15": CancelBooking(user); break;
                case "16": ViewReceipts(user); break;
                case "17": SalesReportMenu(); break;
                case "18": inventory.ViewInventory(); break;
                case "19": RestockInventory(); break;
                case "20": AddInventoryItem(); break;
                case "21": ManageAccounts(); break;
                case "22": break;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    // ---------- STAFF DASHBOARD ----------
    static void ShowStaffDashboard(User user)
    {
        string choice = "";

        while (choice != "15")
        {
            Console.WriteLine();
            Console.WriteLine("===================================");
            Console.WriteLine("========= STAFF DASHBOARD =========");
            Console.WriteLine("===================================");
            Console.WriteLine("Logged in as: " + user.FullName);
            Console.WriteLine("[1] Add Pet");
            Console.WriteLine("[2] View All Pets");
            Console.WriteLine("[3] Search Pet");
            Console.WriteLine("[4] Vaccination History");
            Console.WriteLine("[5] Due and Overdue Report");
            Console.WriteLine("[6] Post a Service");
            Console.WriteLine("[7] View Services and Prices");
            Console.WriteLine("[8] View Available Time (Whole Week)");
            Console.WriteLine("[9] New Booking");
            Console.WriteLine("[10] View Bookings and Payment Status");
            Console.WriteLine("[11] Complete Service and Collect Payment");
            Console.WriteLine("[12] Generate Receipt (View and Print)");
            Console.WriteLine("[13] Cancel Booking");
            Console.WriteLine("[14] View Inventory");
            Console.WriteLine("[15] Logout");
            Console.WriteLine();
            Console.Write("Choose an option: ");
            choice = Input();
            Console.WriteLine();

            switch (choice)
            {
                case "1": AddPet(user); break;
                case "2": petManager.ViewPets(""); break;
                case "3": SearchPet(); break;
                case "4": ViewHistory(user); break;
                case "5": petManager.DueReport(); break;
                case "6": PostService(); break;
                case "7": serviceManager.ViewServices(); break;
                case "8": bookings.ViewAvailableWeek(); break;
                case "9": BookService(user); break;
                case "10": ViewBookings(user); break;
                case "11": CompleteService(user); break;
                case "12": ViewReceipts(user); break;
                case "13": CancelBooking(user); break;
                case "14": inventory.ViewInventory(); break;
                case "15": break;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    // ---------- CUSTOMER DASHBOARD ----------
    static void ShowCustomerDashboard(User user)
    {
        string choice = "";

        while (choice != "10")
        {
            Console.WriteLine();
            Console.WriteLine("===================================");
            Console.WriteLine("======== CUSTOMER DASHBOARD =======");
            Console.WriteLine("===================================");
            Console.WriteLine("Logged in as: " + user.FullName);
            Console.WriteLine("[1] My Pets");
            Console.WriteLine("[2] Add My Pet");
            Console.WriteLine("[3] My Vaccination History");
            Console.WriteLine("[4] Services and Prices");
            Console.WriteLine("[5] View Available Time (Whole Week)");
            Console.WriteLine("[6] Book a Service and Pay");
            Console.WriteLine("[7] My Bookings");
            Console.WriteLine("[8] Cancel My Booking");
            Console.WriteLine("[9] My Receipts");
            Console.WriteLine("[10] Logout");
            Console.WriteLine();
            Console.Write("Choose an option: ");
            choice = Input();
            Console.WriteLine();

            switch (choice)
            {
                case "1": petManager.ViewPets(user.Username); break;
                case "2": AddPet(user); break;
                case "3": ViewHistory(user); break;
                case "4": serviceManager.ViewServices(); break;
                case "5": bookings.ViewAvailableWeek(); break;
                case "6": BookService(user); break;
                case "7": ViewBookings(user); break;
                case "8": CancelBooking(user); break;
                case "9": ViewReceipts(user); break;
                case "10": break;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    static void Main(string[] args)
    {
        // load the saved data from the text files
        accounts.LoadData();
        inventory.LoadData();
        serviceManager.LoadData();
        schedule.LoadData();
        petManager.LoadData();
        bookings.LoadData();
        sales.LoadData();

        string choice = "";

        while (choice != "4")
        {
            Console.WriteLine();
            Console.WriteLine("======================================");
            Console.WriteLine("===== PET CLINIC AND SHOP SYSTEM =====");
            Console.WriteLine("======================================");
            Console.WriteLine("[1] Log in");
            Console.WriteLine("[2] Register as Customer");
            Console.WriteLine("[3] Yearly Service Overview (Bar chart)");
            Console.WriteLine("[4] Exit");
            Console.Write("Choose an option: ");
            choice = Input();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Login();
                    break;

                case "2":
                    RegisterCustomer();
                    break;

                case "3":
                    ShowServiceOverview();
                    break;

                case "4":
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}