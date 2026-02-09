Console.WriteLine(" wite the Bill Amount :");
double billAmount = Convert.ToDouble(Console.ReadLine()) ;
double finalPrice = 0 ;
if (billAmount >= 500) 
{
    finalPrice = billAmount - (billAmount * 0.20);
    Console.WriteLine(" DISCOUNT 20% =>  " + finalPrice);
}
else if(billAmount <=499 &&  billAmount >= 300)
{
    finalPrice = billAmount - (billAmount  * 0.10);
    Console.WriteLine( " DISCOUNT 10% =>  " + finalPrice );
}

else if (billAmount < 300 )
{
   
    finalPrice = billAmount ;
    Console.WriteLine("NO DISCOUNT =>  " + finalPrice ); 
   
}