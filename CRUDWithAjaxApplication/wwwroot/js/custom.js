//Checking the ajax is working or not
//$(document).ready(function () {
//    alert("Hello World");

//});


//Create function to show the employee data
$(document).ready(function () {
    ShowEmployeeData();
});

function ShowEmployeeData() {
    /*debugger*/
    $.ajax({
        url: '/Ajax/EmployeeList',
        type: 'get',
        dataType: 'json',
        contentType: 'application/json;charset=utf-8',
        success: function (result, statu, xhr) {
            var object = '';
            $.each(result, function (index, item) {
                object += '<tr>';
                object += '<td>' + item.id + '</td>';
                object += '<td>' + item.name + '</td>';
                object += '<td>' + item.state + '</td>';
                object += '<td>' + item.city + '</td>';
                object += '<td>' + item.salary + '</td>';

                object += '<td><a class="btn btn-primary" onclick="Edit(' + item.id +')">Edit</a> || <a class="btn btn-danger" onclick="Delete('+item.id+')">Delete</a></td>';
                object += '<tr>';
            });

            $('#table_data').html(object);
        },
        error: function () {
            alert("Data can't get");
        }
    });
};



//Working on AddEmployee Button and show popup

$('#btnAddEmployee').click(function () {
    ClearTextBox();
    $('#EmployeeModal').modal('show');
    $('#empId').hide();
    $('#AddEmployee').css('display', 'block');
    $('#btnUpdate').css('display', 'none');
    $('#employeeHeading').text('Add Employee');

});


//Create function to add Employee
//Click on Save button then it will work.
function AddEmployee() {
    debugger
    var objData = {
        Name: $('#Name').val(),
        State: $('#State').val(),
        City: $('#City').val(),
        Salary: parseFloat($('#Salary').val())
    };

    $.ajax({
        url: '/Ajax/AddEmployee',
        type: 'POST',
        data: objData,
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        dataType: 'json',
        success: function (response) {
            alert('Data Saved');
            //Clear Text box
            ClearTextBox();
            //get all employeekist
            ShowEmployeeData();
            //hide the modal popup
            HideModalPopUp();
            console.log(response);
        },
        error: function (error) {
            alert("Data can't be saved!");
            console.log(error);
        }
    });
}

//Hide the modal popup
function HideModalPopUp() {
    $('#EmployeeModal').modal('hide');
}


//clear the textbox
function ClearTextBox() {
    $('#Name').val('');
    $('#State').val('');
    $('#City').val('');
    $('#Salary').val('');
    $('#EmployeeId').val('');


}

//Delete Functionality

function Delete(id) {
    
    if (confirm('Are you sure, You want to delete this record?')) {
        $.ajax({
            url: '/Ajax/Delete?id=' + id,
            succcess: function () {
                alert('Record Deleted!');
                ShowEmployeeData();
            },
            error: function () {
                alert("Data can't be deleted");
            }
        });
    }
 
}


//Edit Functionality here
function Edit(id) {
    $.ajax({
        url: '/Ajax/Edit?id=' + id,
        type: 'Get',
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        success: function (response) {
            $('#EmployeeModal').modal('show');
            $('#EmployeeId').val(response.id)
            $('#Name').val(response.name);
            $('#State').val(response.state);
            $('#City').val(response.city);
            $('#Salary').val(response.salary);

            //hide the save button 
            //$('#AddEmployee').css('display', 'none');
            //$('#btnUpdate').css('display', 'block');

            $('#AddEmployee').hide();
            $('#btnUpdate').show();
            $('#employeeHeading').text('Update Record');

        },
        error: function () {
            alert('Data Not found!');
        }
    })
   
}

function UpdateEmployee() {
    var objData = {
        Id: $('#EmployeeId').val(),
        Name: $('#Name').val(),
        State: $('#State').val(),
        City: $('#City').val(),
        Salary: parseFloat($('#Salary').val())
    };

    $.ajax({
        url: '/Ajax/Update',
        type: 'POST',
        data: objData,
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        dataType: 'json',
        success: function (response) {
            alert('Data Updated');
            ClearTextBox();
            ShowEmployeeData();
            HideModalPopUp();

        },
        error: function (error) {
            alert("Data can't be Updated!");
        }

    });
}




//Only Search option

function searchEmployee() {
    var name = $('#searchTxt').val();

    $.ajax({
        
        url: '/Ajax/SearchEmployee',
        type: 'GET',
        data: { name: name },
        success: function (data) {
            var html = '';

            $.each(data, function (i, item) {
                html += `<tr>
                            <td>${item.id}</td>
                            <td>${item.name}</td>
                            <td>${item.city}</td>
                            <td>${item.state}</td>
                            <td>${item.salary}</td>
                              <td><a class="btn btn-primary" onclick="Edit(' + item.id +')">Edit</a> || <a class="btn btn-danger" onclick="Delete('+item.id+')">Delete</a></td>
                         </tr>`;
            });

            $('#table_data').html(html);
        },
        error: function () {
            alert("Error loading data");
        }
    });
}





//Search option with Pagination functionality
function loadData(page) {
    var search = $('#searchTxt').val();

    $.ajax({
        url: '/Ajax/GetEmployees',
        type: 'GET',
        data: { search: search, page: page, pageSize: 5 },
        success: function (res) {

            // table data
            var html = '';
            $.each(res.data, function (i, item) {
                html += `<tr>
                             <td>${item.id}</td>
                            <td>${item.name}</td>
                            <td>${item.city}</td>
                            <td>${item.state}</td>
                            <td>${item.salary}</td>
                         </tr>`;
            });
            $('#table_data').html(html);

            // pagination
            var pages = '';
            for (var i = 1; i <= res.totalPages; i++) {
                pages += `<button onclick="loadData(${i})">${i}</button>`;
            }
            $('#pagination').html(pages);
        }
    });
}

//Click on close button 
function closeModal() {
    $('#EmployeeModal').modal('hide');
}

//function closeModal() {
//    var modal = bootstrap.Modal.getInstance(document.getElementById('EmployeeModal'));
//    modal.hide();
//}


