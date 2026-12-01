public class Order {
    public int Id { get; private set; }
    public Product? OrderedProduct { get; private set; }
    public int Quantity { get; private set; }
    public bool IsCompleted { get; private set; }

    public Order(int id, int quantity) {
        Id = id;
        if (quantity < 1) {
            Quantity = 1;
        } else {
            Quantity = quantity;
        }
        OrderedProduct = null;
        IsCompleted = false;
    }

    public bool TryAttach(Product product) {
        if (IsCompleted) {
            return false;
        }
        if (OrderedProduct != null) {
            return false;
        }
        if (!product.IsAvailable) {
            return false;
        }
        if (product.Stock < Quantity) {
            return false;
        }

        OrderedProduct = product;
        return true;
    }

    public bool TryComplete() {
        if (IsCompleted) {
            return false;
        }
        if (OrderedProduct == null) {
            return false;
        }
        if (!OrderedProduct.TrySell(Quantity)) {
            return false;
        }

        IsCompleted = true;
        return true;
    }
}
