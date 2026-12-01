public class Cashier {
    private int _n;
    private int cust_cnt;
    private int _d;
    private int[] _p;
    private int[] _pr;

    private var dict;

    public Cashier(int n, int discount, int[] products, int[] prices) {
        _n = n;
        _d = discount;
        _p = products;
        _pr = prices;
        cust_cnt = 0;

        dict = new Dictionary<int, int>();
        for (int i = 0; i < products.Length; ++i)
        {
            dict[products[i]] = prices[i];
        }

    }
    
    public double GetBill(int[] product, int[] amount) {
        int len = product.Length;
        cust_cnt++;
        double bill = 0;
        for (int i = 0; i < len; ++i)
        {
            bill += dict[product[i]] * amount[i];
        }
        return cust_cnt % _n != 0 ? bill : bill * (100 - _d)/100;
        
    }
}

/**
 * Your Cashier object will be instantiated and called as such:
 * Cashier obj = new Cashier(n, discount, products, prices);
 * double param_1 = obj.GetBill(product,amount);
 */