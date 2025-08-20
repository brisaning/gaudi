[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CriterioJS = {
    back: {
        url: '',
        load: function () {
            jsUtils.loadContent(this.url);
        }
    },
    save: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url);
        },
        submit: function () {
            var obj = $("#SaveForm").serializeObject();
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Operación Realizada");
            jsUtils.closeModal();
            CriterioJS.back.load();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    conjuntoDatos:
    {
        url: '',
        id: '',
        load: function (id) {
            $("#div-conjuntoDatos").load(this.url + '/' + id + "?Token=" + new Date().getTime(), function (response, status, xhr) {
                if (status == "error") {
                    jsUtils.showAlert("error", "No se pudo procesar la solicitud");
                    jsUtils.hideProgress();
                }
            });
            this.id = id;
        },
        reload: function () {
            this.load(this.id);
        },
        save: {
            url: '',
            apiUrl: '',
            apiToken: '',
            open: function () {
                jsUtils.openModal('', this.url);
            },
            submit: function () {
                var obj = $("#SaveForm").serializeObject();
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Operación Realizada");
                jsUtils.closeModal();
                CriterioJS.conjuntoDatos.reload();
                new MvcGrid(document.querySelector('#ConjuntoDatosGrid')).reload();
            },
            onError: function (data) {
                jsUtils.showAlert("error", data.responseText); return null;
            }
        },
        fix: {
            url: '',
            apiUrl: '',
            apiToken: '',
            open: function () {
                jsUtils.openModal('', this.url);
            },
            submit: function () {
                var obj = $("#SaveForm").serializeObject();
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Operación Realizada");
                jsUtils.closeModal();
                CriterioJS.conjuntoDatos.reload();
                new MvcGrid(document.querySelector('#ConjuntoDatosGrid')).reload();
            },
            onError: function (data) {
                jsUtils.showAlert("error", data.responseText); return null;
            }
        }
    },
    registro: {
        add: {
            url: '',
            apiUrl: '',
            apiToken: '',
            open: function (id) {
                jsUtils.openModal('', this.url + '/' + id);
            },
            submit: function () {
                var obj = $("#RegistroForm").serializeObject();
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Registro Creado");
                jsUtils.closeModal();
                new MvcGrid(document.querySelector('#RegistroGrid')).reload();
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
                var obj = $("#RegistroForm").serializeObject();
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Registro Actualizado");
                jsUtils.closeModal();
                new MvcGrid(document.querySelector('#RegistroGrid')).reload();
            },
            onError: function (data) {
                jsUtils.showAlert("error", data.responseText); return null;
            }
        }
    },
    muestra: {
        url: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        add: {
            
             apiUrl: '',
            apiToken: '',
            submit: function () {

                var file = document.querySelector('#Base64').files[0];
                var sinPlantilla = $('#SinPlantilla');
                var sinPlantillaNa = $('#SinPlantillaNA');

                var obj = $("#AddForm").serializeObject();
                console.log(obj);
                console.log(this);


                if (sinPlantilla.prop('checked')) {
                    jsUtils.showProgress();
                    obj.Base64 = "EPS no suministra plantilla";
                    obj.SinPlantilla = true;
                    CriterioJS.muestra.add.load(obj);
                }
                else if (sinPlantillaNa.prop('checked'))
                {
                    jsUtils.showProgress();
                    obj.Base64 = "EPS No Aplica plantilla";
                    obj.SinPlantillaNA = true;
                    CriterioJS.muestra.add.load(obj);
                }
                else {
                    if (file == null) {
                        jsUtils.showAlert("error", "Por favor seleccione el archivo");
                        return null;
                    }

                    jsUtils.showProgress();
                    obj.NombreArchivo = file.name;
                    var reader = new FileReader();
                    reader.readAsDataURL(file);
                    reader.onload = function () {
                        console.log(reader.result);
                        obj.Base64 = reader.result.split(',')[1]
                        CriterioJS.muestra.add.load(obj);
                    };
                    reader.onerror = function (error) {
                        console.log('Error: ', error);
                    };
                }
            },
            load: function (obj) {
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Registro Creado");
                CriterioJS.conjuntoDatos.reload();
                new MvcGrid(document.querySelector('#ConjuntoDatosGrid')).reload();
            },
            onError: function (data) {
                jsUtils.showAlert("error", data.responseText); return null;
            }
        }
    },
    soporte: {
        url: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        add: {
            apiUrl: '',
            apiToken: '',
            submit: function () {


                var file = document.querySelector('#Archivo').files[0];
                if (file == null) {
                    jsUtils.showAlert("error", "Por favor seleccione el soporte");
                    return null;
                }
                var obj = $("#AddForm").serializeObject();
                jsUtils.showProgress();

                obj.NombreArchivo = file.name;
                var reader = new FileReader();
                reader.readAsDataURL(file);
                reader.onload = function () {
                    console.log(reader.result);
                    obj.Base64 = reader.result.split(',')[1]
                    CriterioJS.soporte.add.load(obj);
                };
                reader.onerror = function (error) {
                    console.log('Error: ', error);
                };
            },
            load: function (obj) {
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Registro Creado");
                new MvcGrid(document.querySelector('#SoporteGrid')).reload();
            },
            onError: function (data) {
                jsUtils.showAlert("error", data.responseText); return null;
            }
        },
    },
    comentario: {
        url: '',
        open: function (id) {
            jsUtils.openModal('lg', this.url + '/' + id);
        },
        add: {
            apiUrl: '',
            apiToken: '',
            submit: function () {
                var obj = $("#AddForm").serializeObject();
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Análisis Creado");
                $("#Descripcion").val("");
                new MvcGrid(document.querySelector('#ComentarioGrid')).reload();
            },
            onError: function (data) {
                jsUtils.showAlert("error", data.responseText); return null;
            }
        },
    },
    validation: {
        apiUrl: '',
        apiToken: '',
        submit: function (inp) {
            var tipo = $(inp).attr("tipo");
            if (tipo == "Lista") {
                $("#" + $(inp).attr("target")).val($(inp).children("option:selected").val());
            }
            if (tipo == "MultiLista") {
                var index = $(inp).attr('index');
                var val = '';
                $('[type="checkbox"][index="' + index + '"]:checked').map(function () {
                    val = val.concat(this.value + ',')
                });
                console.log(val);
                $("#" + $(inp).attr("target")).val(val);
            }
            var obj = $("#RegistroForm").serializeObject();
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            data.Columnas.forEach(function (c, i) {
                if (c.ReadOnly)
                    CriterioJS.disable(c.Id, c.Valor);
                else
                    CriterioJS.enable(c.Id, c.Valor);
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

        if (val !== "" && val != $(obj).val()) {
            $(obj).val(val);
            $("p[index='" + obj.attr("target") + "']").html(val);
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