using System;

public class Product
{
    private string _productId;
    private string _name;
    private double _price;
    private int _quantity;

    public Product(string id, string name, double price)
    {
        _productId = id;
        _name = name;
        _price = price;
        _quantity = 1;
    }

    public void SetQuantity(int quantity)
    {
        _quantity = quantity;
    }

    public double GetPrice()
    {
        return _price;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetProductId()
    {
        return _productId;
    }

    public double GetTotalCost()
    {
        return _price * _quantity;
    }
}