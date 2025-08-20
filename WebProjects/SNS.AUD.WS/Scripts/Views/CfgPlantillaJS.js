[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgPlantillaJS = {
    add: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url)
        },
        submit: function () {
            var obj = $("#PlantillaForm").serializeObject();
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Registro creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgPlantillaGrid')).reload();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    edit: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function () {
            debugger
            var obj = $("#PlantillaForm").serializeObject();
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Registro Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgPlantillaGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    back: {
        url: '',
        load: function () {
            jsUtils.loadContent(this.url);
        }
    },
    validation: {
        apiUrl: '',
        apiToken: '',
        submit: function (inp) {
            if ($(inp).attr("tipo") == "Lista") {
                $("#" + $(inp).attr("target")).val($(inp).children("option:selected").val());
            }
            if ($(inp).attr("tipo") == "MultiLista") {
                var val = '';
                $('[type="checkbox"][index="' + $(inp).attr('index') + '"]:checked').map(function () {
                    val = val.concat(this.value + ',')
                });
                console.log(val);
                $("#" + $(inp).attr("target")).val(val);
            }
            var obj = $("#PlantillaForm").serializeObject();
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            data.Columnas.forEach(function (c, i) {
                if (c.ReadOnly)
                    CfgPlantillaJS.disable(c.Id, c.Valor);
                else
                    CfgPlantillaJS.enable(c.Id, c.Valor);
            });
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    disable: function (id, val) {
        obj = $("#" + id);
        if ($(obj).attr("tipo") == "Lista") {
            $("select[index='" + obj.attr("target") + "']").prop('disabled', true);
            $("select[index='" + obj.attr("target") + "']").val(val);
        }
        else if ($(obj).attr("tipo") == "MultiLista") {
            $("input[index='" + obj.attr("target") + "']").prop("disabled", true);
        }
        else
            $(obj).prop('readonly', true);

        $(obj).val(val);
        $("#" + id + "-readonly").val("True");
    },
    enable: function (id, val) {
        obj = $("#" + id);
        if ($(obj).attr("tipo") == "Lista") {
            $("select[index='" + obj.attr("target") + "']").prop('disabled', false);
        }
        else if ($(obj).attr("tipo") == "MultiLista") {
            $("input[index='" + obj.attr("target") + "']").prop("disabled", false);
        }
        else
            $(obj).prop('readonly', false);

        if (val !== "") {
            $(obj).val(val);
        }

        $("#" + id + "-readonly").val("False");
    },
    municipios: {
        apiUrl: '',
        apiToken: '',
        id: '',
        get: function (member, id) {
            this.id = id;
            ApiClient.AjaxGet(this, '/' + $(member).val());
        },
        onSuccess: function (data) {
            var obj = $('#' + this.id);
            obj.html("");
            $.each(data, function (i, d) {
                obj.append('<option value="' + d.Id + '">' + d.Nombre + '</option>');
            });
        },
        onError: function (data) {
            console.log(data);
        }
    }
}