namespace Mission3;

public class FoodItem
{
    public string foodName;
    public string categoryName;
    public int quantity;        
    public DateTime expirationDate;
    
    
    
    public FoodItem(
        string foodName,
        string categoryName,
        int quantity,
        DateTime expirationDate)
    {
        this.foodName =  foodName;
        this.categoryName =  categoryName;
        this.quantity = quantity;
        this.expirationDate =  expirationDate;
    }



}