[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var EntidadAuditoraJS = {
    id: '',
    load: function (id,label) {
        EntidadAuditadaJS.load(id, label);
        EntidadVerificadoraJS.load(id, label);
    },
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
            jsUtils.showAlert("success", "Entidad Auditora creada");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#EntidadAuditoraGrid')).reload();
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
            jsUtils.showAlert("success", "Entidad Auditora Actualizada");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#EntidadAuditoraGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    }
}