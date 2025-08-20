[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgPeriodoJS = {
    add: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url)
        },
       submit: function () {
            debugger
            var obj = ApiClient.SerializeObject("#AddForm");
           if (obj != undefined) {
               var validar = CfgPeriodoJS.ValidateCampos(obj);              
               if (validar == true)
                {
                    ApiClient.AjaxPost(JSON.stringify(obj), this);
                }
            }            
            
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Periodo creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgPeriodoGrid')).reload();
        },
        onError: function (data) {
            //debugger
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
            if (obj != undefined) {
                var validar = CfgPeriodoJS.ValidateCampos(obj);
                //campos diligenciados 
                if (validar == true) {
                    ApiClient.AjaxPost(JSON.stringify(obj), this);
                }
            }
            
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Periodo Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgPeriodoGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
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
    ValidateCampos: function (data) {
        if (data.Codigo == "0") {
            jsUtils.showAlert("error", "Todo los campos son obligatorios");
            return false;
        }
        if (data.FechaInicialCorte == "") {
            jsUtils.showAlert("error", "Todo los campos son obligatorios");
            return false;
        }
        if (data.FechaFinalCorte == "") {
            jsUtils.showAlert("error", "Todo los campos son obligatorios");
            return false;
        }
        if (data.Vigencia == "") {
            jsUtils.showAlert("error", "Todo los campos son obligatorios");
            return false;
        }
        else if (data.Vigencia.toString().length != 4) {
            jsUtils.showAlert("error", "Verifique el campo Vigencia");
            return false;
        }

        if (data.Periodicidad == "0") {
            jsUtils.showAlert("error", "Todo los campos son obligatorios");
            return false;
        }
        //campos diligenciados
        return true;

    },
    onError: function (data) {
        //debugger
        jsUtils.showAlert("error", data.responseText); return null;
    }
    

}

