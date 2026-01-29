function ProductListPage() {
    document.getElementById("content").innerHTML = `
        <h1>All Products</h1>
        <table class="list">
            <tr>
                <td>ID</td>
                <td>Name</td>
                <td>Description</td>
                <td>Price</td>
                <td>Category</td>
                <td>Stock Quantity</td>
            </tr>
        </table>
    `;
    
    fetch(`https://localhost:7169/api`, {
        method: 'GET'
    })
    .then(response => response.json())
    .then(data => {
        data.forEach(item => {
            var row = document.createElement('tr');
            row.innerHTML = `
            <td>${item.productId}</td>
            <td>${item.name}</td>
            <td><textarea readonly rows="2">${item.description}</textarea></td>
            <td>${item.price}</td>
            <td>${item.category}</td>
            <td>${item.stockQuantity}</td>
            `;

            document.getElementsByClassName("list")[0].append(row);
        })
    })
    .catch(error => console.log("Error: " + error.message));
}

function FindProductPage() {
    document.getElementById("content").innerHTML = `
        <h1>Find Product</h1>
        <div id="searchbox">
            <input type="text" id="search" placeholder="Enter product id...">
            <button id="find" onclick="Find()">Search</button>
        </div>
        <table class="list">
            <tr>
                <td>ID</td>
                <td>Name</td>
                <td>Description</td>
                <td>Price</td>
                <td>Category</td>
                <td>Stock Quantity</td>
            </tr>
        </table>
    `;
}

function Find() {
    var id = document.getElementById("search").value;
    var table = document.getElementsByClassName("list")[0];
        
        if(table.children.length > 1) {
            table.removeChild(table.children[1]);
        }

    fetch(`https://localhost:7169/find/${id}`, {
        method: 'GET'
    })
    .then(response => response.json())
    .then(data => {        
        if(data.status == "no") {
            alert("No product with such id found");
            document.getElementById("search").value = "";

            return 0;
        }

        var row = document.createElement('tr');
        row.innerHTML = `
        <td>${data.productId}</td>
        <td>${data.name}</td>
        <td><textarea readonly rows="2">${data.description}</textarea></td>
        <td>${data.price}</td>
        <td>${data.category}</td>
        <td>${data.stockQuantity}</td>
        `;
            
        document.getElementsByClassName("list")[0].append(row);
    })
    .catch(error => console.log("Error: " + error.message));
}

function AddProductPage() {
    document.getElementById("content").innerHTML = `
    <h1>Add Product</h1>
    <table id="addbox">
            <tr>
                <th>Name: </th>
                <td>
                    <input type="text" class="info">
                </td>
            </tr>
            <tr>
                <th>Description: </th>
                <td>
                    <textarea class="info"></textarea>
                </td>
            </tr>
            <tr>
                <th>Price: </th>
                <td>
                    <input type="number" class="info">
                </td>
            </tr>
            <tr>
                <th>Category: </th>
                <td>
                    <input type="text" class="info">
                </td>
            </tr>
            <tr>
                <th>Stock quantity: </th>
                <td>
                    <input type="number" class="info">
                </td>
            </tr>
            <tr>
                <td><button id="ok" onclick="Add()">Add product</button></td>
            </tr>
        </table>
    `;
}

function Add() {
    var  name = document.getElementsByClassName("info")[0].value;
    var description = document.getElementsByClassName("info")[1].value;
    var  price = document.getElementsByClassName("info")[2].value;
    var  category = document.getElementsByClassName("info")[3].value;
    var  quantity = document.getElementsByClassName("info")[4].value;

    if(name == "" || price == "" || category == "" || quantity == "") {
        alert("Please fill all required fields");
        return 0;
    }

    fetch('https://localhost:7169/add', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ "productId": 0, "name": name, "description": description,
             "price": price, "category": category, "stockQuantity": quantity })
    })
    .then(response => response.json())
    .then(data => {
        if (data.status == "ok") {
            alert("Product added");
            document.getElementsByClassName("info")[0].value = "";
            document.getElementsByClassName("info")[1].value = "";
            document.getElementsByClassName("info")[2].value = "";
            document.getElementsByClassName("info")[3].value = "";
            document.getElementsByClassName("info")[4].value = "";
        } else {
            alert("Product already exists");
            document.getElementsByClassName("info")[0].value = "";
            document.getElementsByClassName("info")[1].value = "";
            document.getElementsByClassName("info")[2].value = "";
            document.getElementsByClassName("info")[3].value = "";
            document.getElementsByClassName("info")[4].value = "";
        }
    })
    .catch(error => alert("Error: " + error.message));
}

function EditProductPage() {
    document.getElementById("content").innerHTML = `
        <h1>Edit product</h1>
        <div id="searchbox2">
            <input type="text" id="search2" placeholder="Enter product id...">
        </div>
        <table id="editbox">
            <tr>
                <th>Enter new details</th>
            </tr>
            <tr>
                <th>Name: </th>
                <td>
                    <input type="text" class="info2">
                </td>
            </tr>
            <tr>
                <th>Description: </th>
                <td>
                    <textarea class="info2"></textarea>
                </td>
            </tr>
            <tr>
                <th>Price: </th>
                <td>
                    <input type="number" class="info2">
                </td>
            </tr>
            <tr>
                <th>Category: </th>
                <td>
                    <input type="text" class="info2">
                </td>
            </tr>
            <tr>
                <th>Stock quantity: </th>
                <td>
                    <input type="number" class="info2">
                </td>
            </tr>
            <tr>
                <td><button id="confirm" onclick="Confirm()">Confirm</button></td>
            </tr>
        </table>
    `;
}

function Confirm() {
    var prevId = document.getElementById("search2").value;
    var  name = document.getElementsByClassName("info2")[0].value;
    var description = document.getElementsByClassName("info2")[1].value;
    var  price = document.getElementsByClassName("info2")[2].value;
    var  category = document.getElementsByClassName("info2")[3].value;
    var  quantity = document.getElementsByClassName("info2")[4].value;

    if(name == "" || price == "" || category == "" || quantity == "") {
        alert("Please fill all required fields");
        return 0;
    }

    fetch(`https://localhost:7169/edit/${prevId}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ "productId": 0, "name": name, "description": description,
             "price": price, "category": category, "stockQuantity": quantity })
    })
    .then(response => response.json())
    .then(data => {
        if (data.status == "ok") {
            alert("Product edited");
            document.getElementById("search2").value = "";
            document.getElementsByClassName("info2")[0].value = "";
            document.getElementsByClassName("info2")[1].value = "";
            document.getElementsByClassName("info2")[2].value = "";
            document.getElementsByClassName("info2")[3].value = "";
            document.getElementsByClassName("info2")[4].value = "";
        } else {
            alert("No product found with this id");
        }
    })
    .catch(error => alert("Error: " + error.message));
}

function DeleteProductPage() {
    document.getElementById("content").innerHTML = `
        <h1>Find Product</h1>
        <div id="deletebox">
            <input type="text" id="search3" placeholder="Enter product id...">
            <button id="delete" onclick="Delete()">Delete</button>
        </div>
    `;
}

function Delete() {
    var id = document.getElementById("search3").value;

    fetch(`https://localhost:7169/api/delete/${id}`, {
        method: 'DELETE'
    })
    .then(response => response.json())
    .then(data => {
        if (data.status == "ok") {
            alert("Product deleted");
            document.getElementById("search3").value = "";
        } else {
            alert("Product not found");
            document.getElementById("search3").value = "";
        }
    })
    .catch(error => console.log("Error" + error.message));
}