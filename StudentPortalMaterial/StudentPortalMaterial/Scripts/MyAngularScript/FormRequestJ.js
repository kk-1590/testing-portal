
app.filter('unique', function () {
    return function (items, filterOn) {
        if (filterOn === false) {
            return items;
        }
        if ((filterOn || angular.isUndefined(filterOn)) && angular.isArray(items)) {
            var hashCheck = {}, newItems = [];

            var extractValueToCompare = function (item) {
                if (angular.isObject(item) && angular.isString(filterOn)) {
                    return item[filterOn];
                } else {
                    return item;
                }
            };

            angular.forEach(items, function (item) {
                var valueToCheck, isDuplicate = false;

                for (var i = 0; i < newItems.length; i++) {
                    if (angular.equals(extractValueToCompare(newItems[i]), extractValueToCompare(item))) {
                        isDuplicate = true;
                        break;
                    }
                }
                if (!isDuplicate) {
                    newItems.push(item);
                }
            });
            items = newItems;
        }
        return items;
    };
});
app.filter('capitalize', function () {
    return function (input) {
        if (input.indexOf(' ') !== -1) {
            var inputPieces,
                i;

            input = input.toLowerCase();
            inputPieces = input.split(' ');

            for (i = 0; i < inputPieces.length; i++) {
                inputPieces[i] = capitalizeString(inputPieces[i]);
            }

            return inputPieces.toString().replace(/,/g, ' ');
        }
        else {
            input = input.toLowerCase();
            return capitalizeString(input);
        }

        function capitalizeString(inputString) {
            return inputString.substring(0, 1).toUpperCase() + inputString.substring(1);
        }
    };
});

app.controller('FormRequestCtrl', function ($scope, $window, factoryservice) {
    $scope.getCertificategen = [];
    $scope.pushcertificate = [];
    $scope.Message = "StudentRequestForm";
    $scope.ngreason = '';
    $scope.users = {
        isValid: true
    };
 
    $scope.FileUploadToServer = function (idd) {
        var fileUpload = $("#FileUpload1").get(0);
        var files = fileUpload.files;
        var test = new FormData();
        for (var i = 0; i < files.length; i++) {
            test.append(files[i].name, files[i]);
        }
        
        $.ajax({
            url: '/ImageUpload.ashx?type=Certificate-'+idd,
            type: 'POST',
            data: test,
            contentType: false,
            processData: false,
            success: function (result) {
            },
            error: function (err) {
                alert(err.statusText);
            }
        });
    }
    $scope.Getdata = [];
    $scope.Array = [];
    $scope.GetStatus = [];
    $scope.Reason = '';
    $scope.OTPRequired = 'No';
    $scope.getValue = function () {
        factoryservice.getrecord().then(function (d) {
            $scope.Getdata = d.data.list;
            $scope.contactno = d.data.contact;
            console.log($scope.Getdata);
            console.log($scope.contactno);
            $("#load").hide();
        })
    },
    $scope.getValue();
    var date = new Date();
    var month = date.getMonth() + 1;
    var day = date.getDate();
    var year = date.getFullYear();
    $scope.CurrentDate = day + "-" + month + "-" + year;
    $scope.changeType = function (index) {
        var type = $scope.ngrequesttype;
        $scope.ins = "";
        $scope.Array = [];
        angular.forEach($scope.Getdata, function (value) {
            if (value.RequestType == type) {
                $scope.Array.push({ "Stype": value.SubType });
            }
            
        })
        $("#txt_ngsibtype").focus();
    }
    $scope.doc = "No";
    $scope.ins = "";
    $scope.dis = 'No';
    $scope.SubTypeChange = function () {
        
        var ind = $scope.Getdata.findIndex(x=>x.SubType === $scope.ngsubtype);
        console.log(ind);
        if ($scope.Getdata[ind].DocumentRequired === 'Yes') {
            $scope.doc = "Yes";
        } else {
            $scope.doc = "No";
        }
        $scope.ins = $scope.Getdata[ind].Ins;
        $scope.Reason = $scope.Getdata[ind].Reason;
        $scope.OTPRequired = $scope.Getdata[ind].OTPRequired;
    }
    $scope.Submit = function () {
        
        var ind = $scope.Getdata.findIndex(x=>x.SubType === $scope.ngsubtype);
        var fileExtension="";
        if ($scope.Getdata[ind].DocumentRequired === 'Yes') {
            if (document.getElementById("FileUpload1").value == "") {
                swal("Please Attach Request Letter Scan Copy(.pdf)");
                document.getElementById("FileUpload1").focus();
                $("#load").hide();
                return false;
            } else {
                var fileName = document.getElementById("FileUpload1").value;
                fileExtension = fileName.substr((fileName.lastIndexOf('.') + 1));
            }
        }


        swal({
            title: "Are You Sure To Apply For This Request ?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
        .then((willDelete) => {
            if (willDelete) {
                $("#load").show();
                $scope.PreparedBy = $scope.Getdata[ind].PreparedBy;
                $scope.ID = $scope.Getdata[ind].ID;
                $scope.fileExtension = fileExtension;
                if ($scope.OTPRequired == 'Yes')
                {
                    
                    $scope.mob = $scope.contactno.toString().replace(/^.{6}/g, '******');
                    factoryservice.sendotp($scope.contactno, $scope.ngrequesttype, $scope.ngsubtype).then(function (d)
                    {
                        if (d.data.toString().indexOf("myK") != -1)
                        {
                            $scope.dis = "Yes";
                            $("#mainDiv").hide();
                            $scope.conta = d.data.toString().split(":")[1];
                        } else
                        {
                            swal("Alert", d.data);
                        }
                        $("#load").hide();
                    })
                }
                else
                {
                    $scope.datatSubmitFn($scope.ngrequesttype, $scope.ngsubtype, $scope.ngpurpose, $scope.Getdata[ind].PreparedBy, $scope.Getdata[ind].ID, $scope.fileExtension, $scope.ngreason);
                    
                }

            }
        });
    }
      $scope.proceed = function ()
      {

          if ($("#otp").val() == "")
          {
              swal("Alert", "Please Enter OTP");
              return false;
          }
          if ($("#otp").val().length != 6)
          {
              swal("Alert", "Please Enter Valid OTP");
              return false;
          }
          if ($scope.conta == $("#otp").val())
          {  
              $scope.datatSubmitFn($scope.ngrequesttype, $scope.ngsubtype, $scope.ngpurpose, $scope.PreparedBy, $scope.ID, $scope.fileExtension, $scope.ngreason);
          } else
          {
              swal("Alert", "Please Enter Valid OTP");
              return false;
          }
      }
    $scope.datatSubmitFn = function (ngrequesttype, ngsubtype, ngpurpose, PreparedBy, ID, fileExtension, ngreason)
    {
        factoryservice.Insertrecord(ngrequesttype, ngsubtype, ngpurpose,PreparedBy, ID, fileExtension, ngreason).then(function (d)
        {
            $("#load").show();
            if (document.getElementById("FileUpload1").value != "")
            {
                $scope.FileUploadToServer(ID);
            }
            if (d.data.toString().indexOf("Sorry") == -1)
            {
                swal("Success", d.data, "success");
                document.getElementById("second").click();
            } else
            {
                swal("Alert", d.data);
            }
            $scope.dis = 'No';
            $("#mainDiv").show();
            $("#txt_subject").val("");
            $("#txt_ngrequesttype").val("");
            $("#txt_ngsibtype").val("");
            $("#two").click();
            $("#load").hide();
        });
    }

    $scope.otherDuesPayment = function (TID, Balance)
    {
        factoryservice.paynow(TID, Balance).then(function (d)
        {
            if (d.data.toString().indexOf("Ok:") != -1)
            {
                openMyPayPopUp(d.data.toString().replace("Ok:", ""), 0, 0);
                window.location = "/FeeSubmit/RedirectRequest";
            }
            else
            {
                swal("Alert", d.data);
            }
        })
    }
    $scope.getStatus = function () {
        $("#load").show();
        $scope.GetStatus = [];
        factoryservice.getStatusrecord().then(function (d) {
            $scope.GetStatus = d.data;
            $("#load").hide();
        })
    },
    $scope.deleteRecordf = function (id) {
        swal({
            title: "Are you sure to delete ?",
            text: "Once deleted, you will not be able to recover this record!",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
            .then((willDelete) => {
                if (willDelete) {
                    factoryservice.deleterecord(id).then(function (d) {
                        swal("Deleted!", "Your request deleted successfully.", "success");
                    });
                    swal("Your requested deleted successfully !", {
                        icon: "success",
                    });
                    $scope.getStatus();
                } 
            }); 
    },
    $scope.openUrl = function (ur) {
         openMyPayPopUp(ur, 640, 480)
     }
})
.factory('factoryservice', function ($http) {
    var fac = {};
    fac.getrecord = function () {
        return $http({
            url: '/MyAccount/StudentCertificateRequest'
        })
    },
     fac.Insertrecord = function (param1, param2, param3,param4,param5,param6,param7) {
         return $http({
             url: '/MyAccount/InsertStudentRequest',
             params: { requestype: param1, subtype: param2, purpose: param3, type: param4, reqId: param5, doctype: param6,reason:param7 }
         })
     },
    fac.deleterecord = function (param1) {
        return $http({
            url: '/MyAccount/DeleteStudentRequest',
            params: { rId: param1}
        })
    },
     fac.sendotp = function (param1, param2, param3)
     {
         return $http({
             url: '/MyAccount/SendOtpWithparam',
             params: { no: param1,type:param2,subtype:param3 }
         })
     },
    fac.paynow = function (param1,param2)
    {
        return $http({
            url: '/MyAccount/PaymentIdCard',
            params: { tid: param1,amt:param2 }
        })
    },
    fac.getStatusrecord = function () {
        return $http({
            url: '/MyAccount/FormRequestStatusF'
        })
    }
   
    return fac;
})

