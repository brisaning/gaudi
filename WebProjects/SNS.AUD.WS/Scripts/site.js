$(document).ready(function () {
    $("#sidebarCollapse").on("click", function () {
        $("#sidebar").toggleClass("active");
    });

    $(document).ajaxStart(function () {
        jsUtils.showProgress();
    });

    $(document).ajaxStop(function () {
        jsUtils.hideProgress();
        $('[data-toggle="tooltip"]').tooltip();
    });

    $("[data-toggle=popover]").each(function (i, obj) {
        $(this).popover({
            html: true,
            content: function () {
                var id = $(this).attr('id')
                return $('#popover-content-' + id).html();
            }
        });
    });

    $('body').on('hidden.bs.popover', function (e) {
        $(e.target).data("bs.popover").inState.click = false;
    });

    $(function () {
        $('body').tooltip({ selector: '[data-toggle=tooltip]' });
    })
});

var jsUtils =
{
    spinnerVisible: false,
    loadContent: function (url) {
        $("#PartialContent").load(url + "?Token=" + new Date().getTime(), function (response, status, xhr) {
            if (status == "error") {
                jsUtils.showAlert("error", "No se pudo procesar la solicitud");
                jsUtils.hideProgress();
            }
        }).fadeIn(5000);
    },
    loadMenu: function (id) {
        $("#sidebarMenu").html("");
        $("#sidebarMenu").load("/Home/Menu/" + id + "?Token=" + new Date().getTime(), function () {
        });
        $("#modulos").popover('hide');
    },
    showProgress: function () {
        if (!this.spinnerVisible) {
            $("div#spinner").fadeIn("fast");
            this.spinnerVisible = true;
        }
    },
    hideProgress: function () {
        if (this.spinnerVisible) {
            var spinner = $("div#spinner");
            spinner.stop();
            spinner.fadeOut("fast");
            this.spinnerVisible = false;
        }
    },
    showAlert: function (type, message) {
        $("#alertMsg").html(message);
        switch (type) {
            case "success":
                $("#alert").removeClass("alert-danger");
                $("#alert").addClass("alert-success");
                $("#alertTittle").text("OK");
                break;
            case "error":
                $("#alert").removeClass("alert-success");
                $("#alert").addClass("alert-danger");
                $("#alertTittle").text("Error!");
                break;
        }

        $("#alert").show();
        setTimeout(function () {
            $("#alert").hide();
        }, 4000);
    },
    openModal: function (size, url) {
        if (url === '') {
            jsUtils.showAlert('error','url inválida');
        }

        $("#ModalContent").html("");
        $("#ModalContent").removeClass("modal-lg");
        $("#ModalContent").removeClass("modal-sm");
        switch (size) {
            case "lg":
                $("#ModalContent").addClass("modal-lg");
                break;
            case "sm":
                $("#ModalContent").addClass("modal-sm");
                break;
        }
        if (url.includes("?"))
            url = url + "&";
        else
            url = url + "?";

        $("#ModalContent").load(url + "Token=" + new Date().getTime(), function () {
        });
        $("#Modal").modal("show");
    },
    closeModal: function () {
        $("#Modal").modal("hide");
    },
    tooltips: function () {
        $('[data-toggle="tooltip"]').tooltip();
    },   
    initDatePicker: function (options) {
        if (options === null) {
            options = {
                minDate: moment("01/01/1900"),
                maxDate: moment().add(5, 'years'),
            };
        }

        $("._dateFormatField").datetimepicker(
            {
                format: "DD/MM/YYYY",
                minDate: options.minDate,
                maxDate: options.maxDate,
                showTodayButton: true,
                showClose: true,
                useStrict: true,
                locale: 'es'
            });
    },  
    disable: function (id, val) {
        obj = $("#" + id);
        var tipo = $(obj).attr("tipo");
        if ($(obj).attr("tipo") == "Lista") {
            $(obj).prop('disabled', true);
        }
        else
            $(obj).prop('readonly', true);

        $(obj).val(val);
        $("#" + id + "-readonly").val("True");
    },
    enable: function (id) {
        obj = $("#" + id);
        var tipo = $(obj).attr("tipo");
        if ($(obj).attr("tipo") == "Lista") {
            $(obj).prop('disabled', false);
        }
        else
            $(obj).prop('readonly', false);

        $("#" + id + "-readonly").val("False");
    },
    getBase64: function (file) {
        var reader = new FileReader();
        reader.readAsDataURL(file);
        reader.onload = function () {
        };
        reader.onerror = function (error) {
            console.log('Error: ', error);
        };
    }
}
