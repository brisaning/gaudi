[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgBateriaJS = {
    subTipos: {
        apiUrl: '',
        apiToken: '',
        get: function (member) {
            ApiClient.AjaxGet(this, '/' + $(member).val());
        },
        onSuccess: function (data) {
            $('#IdTrSubTipo').html("");
            $.each(data, function (i, d) {
                $('#IdTrSubTipo').append('<option value="' + d.Id + '">' + d.Descripcion + '</option>');
            });
        },
        onError: function (data) {
            console.log(data);
        }
    },
    add: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url)
        },
        submit: function () {
            var obj = ApiClient.SerializeObject("#AddForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Bateria creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgBateriaGrid')).reload();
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
            var obj = ApiClient.SerializeObject("#EditForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Bateria Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgBateriaGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    editCriterio: {
        url: '',
        apiUrl: '',
        apiToken: '',
        idCfgBateria: '',
        open: function (id) {
            this.idCfgBateria = id;
            jsUtils.openModal('lg', this.url + '/' + id);
        },
        submit: function (id, check) {
            var obj = {
                IdCfgBateria: this.idCfgBateria,
                IdCfgCriterio: id,
                Activo: check.checked
            };
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Bateria Actualizada");
            new MvcGrid(document.querySelector('#CfgBateriaGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    }
}