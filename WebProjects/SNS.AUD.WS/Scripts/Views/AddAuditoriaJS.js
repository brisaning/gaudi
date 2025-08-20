[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var AddAuditoriaJS = {
    id: '',
    auditorias: {
        url: '',
        load: function () {
            jsUtils.loadContent(this.url);
        }
    },
    load: function (id) {
        var grid = new MvcGrid(document.querySelector('#EAuditadasGrid'));
        grid.query.set('id', $(id).val());
        grid.reload();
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
            jsUtils.showAlert("success", "Auditoría creada correctamente");
            jsUtils.closeModal();
            AddAuditoriaJS.auditorias.load();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    municipios: {
        apiUrl: '',
        apiToken: '',
        get: function (member) {
            ApiClient.AjaxGet(this, '/' + $(member).val());
        },
        onSuccess: function (data) {
            $('#IdMunicipio').html("");
            $.each(data, function (i, d) {
                $('#IdMunicipio').append('<option value="' + d.Id + '">' + d.Nombre + '</option>');
            });
        },
        onError: function (data) {
            console.log(data);
        }
    },
}