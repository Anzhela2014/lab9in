public class Order {
    public int Id { get; private set; }
    public Product? OrderedProduct { get; private set; }
    public int Quantity { get; private set; }
    public OrderStatus Status { get; private set; }

    public Order(int id, int quantity) {
        Id = id;
        if (quantity < 1) {
            Quantity = 1;
        } else {
            Quantity = quantity;
        }
        OrderedProduct = null;
        Status = OrderStatus.Open;
    }

    public bool TryAttach(Product product) {
        if (Status != OrderStatus.Open) {
            return false;
        }
        if (!product.IsAvailable) {
            return false;
        }
        if (product.Stock < Quantity) {
            return false;
        }

        OrderedProduct = product;
        Status = OrderStatus.Attached;
        return true;
    }

    public bool TryComplete() {
        if (Status != OrderStatus.Attached) {
            return false;
        }
        if (OrderedProduct == null) {
            return false;
        }
        if (!OrderedProduct.TrySell(Quantity)) {
            return false;
        }

        Status = OrderStatus.Completed;
        return true;
    }

    public bool TryCancel() {
        if (Status != OrderStatus.Open && Status != OrderStatus.Attached) {
            return false;
        }

        Status = OrderStatus.Cancelled;
        return true;
    }
}
