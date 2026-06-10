$(document).ready(function () {

    $("#submitForm").click(function () {
        $.ajax({
            url: "/Home/FromForm",
            type: "POST",
            data: getData(),
            success: function (response) {
                renderJson(response);
            },
            error: function (xhr) {
                renderError(xhr);
            }
        });
    });

    $("#submitJson").click(function () {
        $.ajax({
            url: "/Home/FromBody",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(getData()),
            success: function (response) {
                renderJson(response);
            },
            error: function (xhr) {
                renderError(xhr);
            }
        });
    });

    $("#submitQuery").click(function () {
        $.ajax({
            url: "/Home/FromQuery",
            type: "GET",
            data: getData(),
            success: function (response) {
                renderJson(response);
            },
            error: function (xhr) {
                renderError(xhr);
            }
        });
    });

    $("#clearBtn").click(function () {
        clearOutput();
    })

    function getData() {
        return {
            id: Number($("#id").val()),
            name: $("#name").val(),
            description: $("#description").val(),
            price: Number($("#price").val()),
            stockQuantity: Number($("#stockQuantity").val())
        };
    }

    function renderJson(data) {
        $("#errors").html("");
        $("#jsonOutput").text(JSON.stringify(data, null, 4));
    }

    function clearOutput() {
        $("#jsonOutput").text("");
    }

    function renderError(xhr) {
        $("#errors").html("Something went wrong.");
        $("#jsonOutput").text(xhr.responseText);
    }
});