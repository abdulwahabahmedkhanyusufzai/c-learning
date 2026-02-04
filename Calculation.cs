namespace CalculationApp{
class Calculations{
    static void Main(string[] args) {
    // We don't need to give 'result' a value here
    int walletBalance = 1000;
    GetCalculations(10, 5, out int sum, out int product);
    SpendMoney(ref walletBalance,2500);
    Console.WriteLine($"Balance is {Balance}");
    Console.WriteLine($"Sum: {sum}, Product: {product}");
}

static void GetCalculations(int a, int b, out int add, out int multiply) {
    add = a + b;      // Mandatory to assign value
    multiply = a * b; // Mandatory to assign value
}
static void SpendMoney(int walletBalance,int balance){
    if(amount <= walletBalance){
        walletBalance -= amount;
Console.WriteLine($"Successfully spent {amount}");
            } else {
                Console.WriteLine("Insufficient funds!");
            }
        }
}
}