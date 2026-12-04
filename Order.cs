public class Order {
    public int Id { get; private set; } //НОМЕР ЗАКАЗА
    public Product? OrderedProduct { get; private set; } //сыслка на товар
    public int Quantity { get; private set; } //шт товаров
    public OrderStatus Status { get; private set; } //nash status tovara

    public Order(int id, int quantity) {
        Id = id;
        if (quantity < 1) {
            Quantity = 1;
        } else {
            Quantity = quantity;
        }
        OrderedProduct = null; //пока товар не выбран 
        Status = OrderStatus.Open;
    }

    public bool TryAttach(Product product) {
        if (Status != OrderStatus.Open) { //если уже выполняется то отказ
            return false;
        }
        if (!product.IsAvailable) {
            return false;
        }
        if (product.Stock < Quantity) {
            return false;
        }

        OrderedProduct = product; //сохр ссылку на товар еси все ок
        Status = OrderStatus.Attached;
        return true;
    }

    public bool TryComplete() {
        if (Status != OrderStatus.Attached) { //защита от двойного списания товара
            return false;
        }
        if (OrderedProduct == null) {
            return false;
        }
        if (!OrderedProduct.TrySell(Quantity)) { //если товар раскупили то фолс 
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
