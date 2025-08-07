app.filter('TitleCase', function () {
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
app.service("videoService", function () {
    this.link = "";
    this.play = false;
    this.extension = "";

});
app.controller("homeIndexCntrl", function ($scope, myService, $sce, videoService, $rootScope, NoteVideoService, myFactory, $timeout) {
    $scope.parseInt = parseInt;
    $scope.list = [];
    $scope.hlist = [];
    $scope.gData = [];
    $scope.gSub = [];
    $scope.aDetails = {};
    $scope.moduleList = {};
    $scope.moduleLink = {};
    $scope.marks = {};
    $scope.Alist = {};
    $scope.users = { isValid: true };
    $scope.overAllAP = 0;
    $scope.cpiProgress = [];
    $scope.spiProgress = [];

    $scope.per = function (arr) {
        var options = {
            chart: {
                height: 350,
                type: 'bar',
                toolbar: {
                    show: false
                }
            },
            plotOptions: {
                bar: {
                    horizontal: true,
                }
            },
            dataLabels: {
                enabled: true
            },
            series: [{
                name: "Attendance ",
                data: $scope.gData
            }],
            xaxis: {
                categories: $scope.gSub,
            },
            tooltip: {
                y: {
                    formatter: function (value) {
                        return value + " %";
                    }
                },
                z: {
                    formatter: undefined,
                    title: 'Size: '
                },
            }
        }

        var chart = new ApexCharts(
            document.querySelector("#perChart"),
            options
        );
        chart.render();

        //var option2 = {
        //    chart: {
        //        height: 350,
        //        type: 'radialBar',
        //    },
        //    plotOptions: {
        //        radialBar: {
        //            startAngle: -135,
        //            endAngle: 135,
        //            dataLabels: {
        //                name: {
        //                    fontSize: '16px',
        //                    color: undefined,
        //                    offsetY: 120
        //                },
        //                value: {
        //                    offsetY: 76,
        //                    fontSize: '22px',
        //                    color: undefined,
        //                    formatter: function (val) {
        //                        return val + "%";
        //                    }
        //                }
        //            }
        //        }
        //    },
        //    fill: {
        //        type: 'gradient',
        //        gradient: {
        //            shade: 'dark',
        //            shadeIntensity: 0.15,
        //            inverseColors: false,
        //            opacityFrom: 1,
        //            opacityTo: 1,
        //            stops: [0, 50, 65, 91]
        //        },
        //    },
        //    stroke: {
        //        dashArray: 4
        //    },
        //    series: [arr[0].OverAllP],
        //    labels: ["Attendance"],
        //};
        //var chart2 = new ApexCharts(document.querySelector("#overAllG"), option2);
        //chart2.render();

    },
        $scope.GetRank = function (type1) {
            if (true) {
                $scope.RankList = [];
                var Path = "/Home/GetRankInUniversity";
                var noP = {
                    Text: type1,
                };
                var feeSp = myService.UserLogin(noP, Path);
                feeSp.then(function (d) {
                    $scope.RankList = d.data;
                });
            }
        },
        $scope.loadB = function () {
            $("#load").show();
            var Path = "/Home/HomeIndex";
            var noP = "";
            var feeSp = myService.UserLogin(noP, Path);
            feeSp.then(function success(d) {
                $scope.list = d.data.listD;
                $scope.hlist = d.data.hl;
                $scope.cpiProgress = d.data.prgList;
                $scope.mappedSubject = d.data.mappedSubject;
                
                if ($scope.list.length > 0) {
                    $scope.overAllAP = $scope.list[0].OverAllP;
                }
                angular.forEach($scope.list, function (user) {
                    $scope.gData.push(user.AttPer);
                    $scope.gSub.push(user.SuCode);
                })
                $scope.per($scope.list);
                if ($scope.cpiProgress.length > 0) {
                    $scope.GetRank("Branch");
                } else {
                    $("#progress").hide();
                }
            }, function error(d) {
                console.log("Error in HomeIndexj -> loadB Function");
            })
            $("#load").hide();
        },
        $scope.loadB(),
        $scope.prep = 0;
    $scope.lprep = [];
    $scope.LoadPrep = function () {
        if ($scope.prep == 0) {
            $("#loadPrep").show();
            var Path = "/Home/GetPrepAttDetails";
            var noP = "";
            var feeSp31 = myService.UserLogin(noP, Path);
            feeSp31.then(function success(d) {
                $scope.lprep = d.data;
                $scope.prep = 1;
            }, function error(d) {
                console.log("Error in HomeIndexj -> GetPrepDetails Function", d.data.status);
            })
            $("#loadPrep").hide();
        }


    }
    $scope.prepAtt = {};
    $scope.LoadPrepAttendance = function (batch, index) {

        var Path = "/Home/PrepAttendance";
        var noP = {
            Text: batch,
        };
        var feeSp31 = myService.UserLogin(noP, Path);
        feeSp31.then(function success(d) {
            $scope.prepAtt[index] = d.data;

        }, function error(d) {
            console.log("Error in HomeIndexj -> LoadPrepAttendance Function");
        })

    }
    $scope.showCourseContent = function (txt, vall, pIndx) {
        $("#courseContent_" + pIndx).show();
        var Path = "/Home/CourseContentF";
        var noP = {
            Text: txt,
            Value: vall,
        };
        var feeSp3 = myService.UserLogin(noP, Path);
        feeSp3.then(function success(d) {
            $scope.moduleList[pIndx] = d.data.ccList;
            $scope.moduleLink[pIndx] = d.data.llist;
        }, function error(d) {
            console.log("Error in HomeIndexj -> showCourseContent Function");
        })
        $("#courseContent_" + pIndx).hide();
    },
        $scope.showMarks = function (row, pIndx) {
            $("#ll_" + pIndx).show();
            $scope.marks[pIndx] = "";
            var Path = "/Home/TermWiseMarks";
            var noP = "";
            var feeSp4 = myService.UserLogin(noP, Path);
            feeSp4.then(function success(d) {
                $scope.marks[pIndx] = d.data;
            }, function error(d) {
                console.log("Error in HomeIndexj -> showMarks Function");
            })
            $("#ll_" + pIndx).hide();
        },
        $scope.showAssignment = function (type, code, pIndx) {

            var Path = "/Home/AssigmentES";
            var noP = {
                Text: type,
                Value: code
            };
            var feeSp5 = myService.UserLogin(noP, Path);
            feeSp5.then(function success(d) {
                $scope.Alist[pIndx] = d.data;

            }, function error(d) {
                console.log("Error in HomeIndexj -> showAssignment Function");
            })
        },
        $scope.notes = {};
    $scope.notesNor = {};
    $scope.notesVi = {};


    //window.onresize = function () {
    //    $scope.showNotes();
    //}
    $scope.ratingChanged = false;
    //begin submit rating
    $scope.submitRating = function (rating, containerID, LDPId) {
        $(containerID).contents().find('.ratingStar').each(function (index) {
            if (index <= rating) {
                if ($(this).hasClass('blackColor')) { $(this).removeClass('blackColor'); $(this).addClass('yellowColor') }
            } else {
                $(this).removeClass('yellowColor'); $(this).addClass('blackColor')
            }
        });
        NoteVideoService.recordVideoTime("/Home/UpdateRating", { "Rating": rating + 1, "LDPId": LDPId }).then(function (d) {
            if (d.data.status = "Success") {
                document.getElementById('#noteID_rating_' + LDPId).innerHTML = rating + 1;
            } else {
                alert("Sorry !! Error in record processing");
            }
        })
    }
    //End submit rating

    $scope.showTooltip = function (containerID) {


        $('#toolTip').show();
    }


    //begin calculate the video percentage
    function convertToPercent(watchTime) {
        var aa = watchTime.toString().split(":");
        return parseInt(aa[0] * 3600) + parseInt(aa[1]) * 60 + parseInt(aa[2]);
    }
    //end calculate the video percentage

    function roundToTwo(num) {
        return +(Math.round(num + "e+2") + "e-2");
    }
    $scope.PullProgressReport = function (subjectCode, topicCode, LDPId) {
        NoteVideoService.recordVideoTime("/Home/FetchProgressReport", { "subjectCode": subjectCode, "topicCode": topicCode, "LDPId": LDPId }).then(function (d) {
            if (d.data) {

                var video = document.querySelector('.container video');
                //var t = parseInt((((parseInt(d.data.watchedTime) * 100) / parseInt(d.data.TotalVideo)) + ((parseInt(d.data.pdfAttempted) * 100) / parseInt(d.data.TotalPdf)) + ((parseInt(d.data.pptx) * 100) / parseInt(d.data.TotalPpt))) / 3)
                var t = ((parseInt(d.data.video) ? parseInt(d.data.video) : 0) + (parseInt(d.data.pdf) ? parseInt(d.data.pdf) : 0) + (parseInt(d.data.pptx) ? (parseInt(d.data.pptx) * 100) / parseInt(d.data.TotalPpt) : 0)) / 3;

                $rootScope.$broadcast('eventBroadcastedName', {
                    "VideoPercentage": parseInt(d.data.video) ? parseInt(d.data.video) : 0,
                    "pdfPercentage": parseInt(d.data.pdf) ? parseInt(d.data.pdf) : 0,
                    "pptPercentage": parseInt(d.data.pptx) ? (parseInt(d.data.pptx) * 100) / parseInt(d.data.TotalPpt) : 0,

                    "watchedTime": parseInt(d.data.watchedTime),
                    "pdfAttempted": parseInt(d.data.pdfAttempted),
                    "pptProgress": parseInt(d.data.pptx),

                    "TotalVideo": parseInt(d.data.TotalVideo),
                    "TotalPDF": parseInt(d.data.TotalPdf),
                    "TotalPpt": parseInt(d.data.TotalPpt),

                    "OverallPercentage": roundToTwo(t, 2)
                });
            } else {
                $rootScope.$broadcast('eventBroadcastedName', {
                    "VideoPercentage": 0,
                    "watchedTime": 0,
                    "pdfProgress": 0,
                    "pdfPercentage": 0,
                    "pptProgress": 0
                });
            }
        });
    }

    //start video
    $scope.startNotesVideo = function (category, subjectCode, topicCode, LDPId) {
        $scope.subjectCode = subjectCode, $scope.topicCode = topicCode;
        $rootScope.$broadcast('startNotesVideo', { "subjectCode": subjectCode, "topicCode": topicCode, "category": category, "LDPId": LDPId });
    }
    //end video
    $scope.startNotesPDF = function (category, subjectCode, topicCode, LDPId) {
        $scope.subjectCode = subjectCode, $scope.topicCode = topicCode;
        $rootScope.$broadcast('startNotesPDF', { "subjectCode": subjectCode, "topicCode": topicCode, "category": category, "LDPId": LDPId });
    }
    $scope.startNotesPPT = function (category, subjectCode, topicCode, LDPId) {
        $scope.subjectCode = subjectCode, $scope.topicCode = topicCode;
        $rootScope.$broadcast('startNotesPPT', { "subjectCode": subjectCode, "topicCode": topicCode, "category": category, "LDPId": LDPId });
    }
    //PDF view start 
    $scope.toggleFullscreen = function (buttonNumber, subjectCode, topicCode) {
        //if (checkDevtools()) {
        //    alert("Close the Developer Tools Then Try Access");
        //    return;
        //}
        myFactory.setData({ "subjectCode": subjectCode, "topicCode": topicCode });
        $rootScope.$emit("toggleFullScreen", { "buttonNumber": buttonNumber });


    }

    //PDF view end


    //Begin discussionForum
    $scope.discussionForumBatchWise = function (batchCode, index) {
        $rootScope.$broadcast('discussionForumBatchWise', { "batchCode": batchCode, "index": index })
    }

    $scope.discussionCom = {};
    $scope.discussionForum = function (batchCode, index) {
        $('#DiscussionForum').css("display", "block");
        NoteVideoService.recordVideoTime('/Home/Communication').then(function (d) {

            if (d.data) {
                $scope.discussionCom = d.data;

            } else {
                alert("Sorry !! Error during record processing");
            }
        })

        // $rootScope.$broadcast('discussionForum', { "batchCode": batchCode, "index": index })
    }
    $scope.submitMessage = function (batchCode, chatMessage) {

        NoteVideoService.recordVideoTime('/Home/SubmitMessage', { "batchCode": batchCode, "chatMessage": chatMessage }).then(function (d) {
            if (d.data == 'success') {

            } else {
                alert("Sorry !! Error during record processing");
            }
        })
    }
    //End discussionForum



    //begin notes data 
    $scope.showNotes = function (type, pIndx) {

        $scope.type = type;
        var count = 1;
        var sliderLength = 0;
        var completeSliderWidth = 0;
        var Path = "/Home/OnlineNotes";
        var noP = {
            Text: type,
        };
        document.getElementById("loader_" + pIndx).style.display = "block";
        var feeSp5 = myService.UserLogin(noP, Path);
        feeSp5.then(function success(d) {
            document.getElementById("loader_" + pIndx).style.display = "none";
            $scope.notes[pIndx] = d.data;
            sliderLength = $scope.notes[pIndx].length;
            completeSliderWidth = sliderLength * 25;

            $('.noteSliderWrapper').css('width', $('.clasForWidthCalculateForSlide').width());
            setTimeout(function () {
                var slideWidth = document.getElementsByClassName('slide')[0].clientWidth * 4;
                document.getElementById('sliderWrapper_' + pIndx).style.maxWidth = slideWidth * sliderLength + "px";
            }, 100);

            $("#prev" + pIndx).click(function () {
                if (count != 1 && count != 0) {
                    plusSlides(-1, count, sliderLength); count--;
                }
            });
            $("#next" + pIndx).click(function () {

                //if ((count - 1) + 4 != sliderLength) {
                if ((count + 2) <= sliderLength) {
                    plusSlides(1, count, sliderLength); count++;
                }
            });
            //setTimeout(function () {
            //    d.data.map((el, index) => {
            //        
            //        const ctx = document.getElementById("img_canvas_" + el.LDPId).getContext('2d');                   
            //        const width = 300;
            //        const height = 150;
            //        const grd = ctx.createLinearGradient(10, 100, 80, 80);
            //        grd.addColorStop(0, "#38bdf0");
            //        grd.addColorStop(1, "#18d8e4");
            //        //ctx.strokeStyle = "#fff";
            //        ctx.fillStyle = grd;
            //        ctx.fillRect(0, 0, width, height);
            //        //ctx.lineWidth = 1;
            //        ctx.font = "35px arial";
            //        //ctx.direction = "ltr";
            //        //ctx.capitalizeString = true;
            //        //ctx.textBaseline = "hanging";                     
            //        ctx.fillText(el.SubTopicName, 30, 30);
            //    });
            //}, 500)



        }, function error(d) {
            console.log("Error in HomeIndexj -> showNotes Function");
        })






    }

    //End notes data
    //Begin notes slide
    function plusSlides(b, count, sliderLength) {
        if (count == 1 && b == -1) {
            document.getElementById("sliderRow").style.left = 0 + 'px';
        }
        if (count != 1 && b == -1 && document.getElementById("sliderRow").style.left != "") {
            //var scrollWidth = document.getElementById("sliderRow").clientWidth / sliderLength;
            var scrollWidth = document.getElementsByClassName('slide')[0].clientWidth;
            document.getElementById("sliderRow").style.left = parseInt(document.getElementById("sliderRow").style.left) + scrollWidth + 'px';
        } else {
            var scrollWidth = document.getElementById("sliderRow").clientWidth / sliderLength;
            document.getElementById("sliderRow").style.left = scrollWidth + 'px';
        }
        if (b == 1 && (count != sliderLength)) {
            var scrollWidth = document.getElementsByClassName('slide')[0].clientWidth;
            scrollWidth = scrollWidth * count
            document.getElementById("sliderRow").style.left = '-' + scrollWidth + 'px'
        }
    }

    //End Notes Slider
    $scope.showVideos = function (type, code, pIndx) {
        var Path = "/Home/NoteVideos";
        var noP = {
            Text: type,
            Value: code
        };
        var feeSp5 = myService.UserLogin(noP, Path);
        feeSp5.then(function success(d) {
            $scope.notesVi[pIndx] = d.data;

        }, function error(d) {
            console.log("Error in HomeIndexj -> showNotes Function");
        })
    },
        $scope.default = false;
    $scope.trustSrc = function (src) {
        return $sce.trustAsResourceUrl(src);
    }
    $scope.LoadVideo = function (inde, ur, ext) {
        // $("#myModalVideo").modal("show");
        $scope.default = true;
        $scope.url1 = ur;
        videoService.link = ur;
        $scope.$emit("MyFunction");
        videoService.extension = ext;
        $scope.$emit("MyFunction");
        videoService.play = true;
        $scope.$emit("MyFunction");
        //$scope.default = true;

    }
    $scope.postAssignment = function (row, type, code, scode, pIndex) {
        if (document.getElementById("postedFile" + code + row).value == "") {
            sweetAlert("Alert", "Please Attach Assignment Copy(.pdf)");
            document.getElementById("postedFile" + code + row).focus();
        }
        else {

            swal({
                title: "Are You Sure To Upload Your Solution?",
                text: "Once Uploaded, You Can Not Roll Back This Assignment!",
                icon: "warning",
                buttons: true,
                dangerMode: true,
            })
                .then((willDelete) => {
                    if (willDelete) {
                        $("#loading_" + row).show();
                        var fileName = document.getElementById("postedFile" + code + row).value;
                        var fileExtension = fileName.substr((fileName.lastIndexOf('.') + 1));
                        var aid = angular.copy($scope.Alist[pIndex][row].EID);
                        {
                            var fileUpload = $("#postedFile" + code + row).get(0);
                            var files = fileUpload.files;
                            var test = new FormData();
                            for (var i = 0; i < files.length; i++) {
                                test.append(files[i].name, files[i]);
                            }
                            $.ajax({
                                url: "/ImageUpload.ashx?type=Assignment-" + aid + "-" + type,
                                type: 'POST',
                                data: test,
                                cache: false,
                                contentType: false,
                                processData: false,
                                success: function (file) {
                                    if (file.name == "Success") {
                                        var Path = "/Home/SubmitAssignment";
                                        var noP = {
                                            Batch: $scope.Alist[pIndex][row].TransactionId + "#" + fileExtension + "#" + type
                                        };
                                        var feeSp1 = myService.UserLogin(noP, Path);
                                        feeSp1.then(function success(d) {
                                            swal(d.data);
                                            $scope.showAssignment(type, scode, pIndex);
                                            $("#loading_" + row).hide();
                                        }, function error(d) {
                                            console.log("Error in HomeIndexj -> postAssignment Function");
                                            $("#loading_" + row).hide();
                                        });
                                    }
                                    else {
                                        swal("Alert", "Some Error Occured During File Uploading.Please Try After Some Time");
                                        $("#loading_" + row).hide();
                                    }
                                },
                                error: function (file) {
                                    swal("Alert", "Some Error Occured During File Uploading.Please Try After Some Time");
                                    $("#loading_" + row).hide();
                                }
                            });
                        }
                    }
                });
        }
    }
    $scope.openUrl = function (ur) {
        openMyPayPopUp(ur, 640, 480)
    }
    $scope.showAttendance = function (batchid, pIndx) {
        $("#load_" + pIndx).show();
        var Path = "/Home/DateWiseAttendance";
        var noP = {
            Batch: batchid
        };
        var feeSp1 = myService.UserLogin(noP, Path);
        feeSp1.then(function success(d) {
            $scope.aDetails[pIndx] = d.data;
            $("#load_" + pIndx).hide();
        }, function error(d) {
            console.log("Error in HomeIndexj -> showAttendance Function");
        });

    },
        $scope.timetable = [];
    var today = new Date();
    var strt = (today.getMonth() + 1) + "/" + today.getDate() + "/" + (today.getFullYear());
    //var strt = "04/02/2019";
    $scope.td = strt;
    $scope.loadR = function () {
        $("#load").show();
        $scope.timetable = [];
        var Path = "/MyAccount/GetTimeTable";
        var noP = {
            text: $scope.td
        };
        var feeSp = myService.UserLogin(noP, Path);
        feeSp.then(function (d) {
            $scope.timetable = d.data;
            $("#load").hide();
        });
    },
        $scope.loadR();
    $scope.ff = 0;
    $scope.SPIprogress = function () {
        if ($scope.ff == 0) {
            var Path = "/Home/GetProgressRank";
            var noP = {
                Text: "SPI",
            };
            var feeSp = myService.UserLogin(noP, Path);
            feeSp.then(function (d) {
                $scope.spiProgress = d.data;
                $scope.ff = 1;
            });
        }
    }
    $scope.RankList = [];
    $scope.openP = function (url) {
        PopUpOpen(url, 0, 0);
    }
    function FileUploadToServer(aid, type, code, row) {
        //alert(document.getElementById("postedFile" + code + row).value);
        var fileUpload = $("#postedFile" + code + row).get(0);
        var files = fileUpload.files;
        var test = new FormData();
        for (var i = 0; i < files.length; i++) {
            test.append(files[i].name, files[i]);
        }
        $.ajax({
            url: "/ImageUpload.ashx?type=Assignment-" + aid + "-" + type,
            type: 'POST',
            data: test,
            cache: false,
            contentType: false,
            processData: false,
            success: function (file) {
                alert(file.name);
                return file.name;
                $('#postedFile').val("");
            }
        });
    }
});


/*Begin note online stude section */

app.service('NoteVideoService', function ($http) {
    this.recordVideoTime = function (Path, data) {
        var response = $http({
            method: 'post',
            url: Path,
            data: JSON.stringify(data),
            dataType: "json"
        })
        return response;
    }

});
app.factory('myFactory', function ($rootScope) {
    var data = {};
    return {
        setData: function (newData) { data = newData; },
        getData: function () { return data; }
    }
});
app.controller("playNotesVideo", function ($scope, NoteVideoService, $sce, videoService, $rootScope, myFactory) {
    var attachmentID;
    var video = document.querySelector('.container video#notesVideoPlayer');

    $scope.VideoURL = '';
    $scope.$on('AttchmentID', function (event, data) {

        attachmentID = data.attachmentId;
        console.log("g",data);
        if (isNull(data.attachmentData) || isNull(data.attachmentData.pauseTime)) {
            //console.log("in 0")
            video.currentTime = 0;
        }
        else {           
            setTimeout(function () {
                video.currentTime = parseInt(data.attachmentData.pauseTime);
                var storedPauseTime = data.attachmentData.pauseTime;
                document.getElementById('storedPauseTime').value = storedPauseTime;
                //console.log(data.attachmentData.pauseTime, "ii", video.currentTime);
            }, 110);
           
        }
        $scope.VideoURL = data.VideoURL;        

    })

    function isNull(s) {
        return s == null || s == undefined || s == "";
    }
    function convertTime(inputSeconds) {
        var sec_num = parseInt(inputSeconds); // don't forget the second param
        var hours = Math.floor(sec_num / 3600);
        var minutes = Math.floor((sec_num - (hours * 3600)) / 60);
        var seconds = sec_num - (hours * 3600) - (minutes * 60);
        if (hours < 10) { hours = "0" + hours; }
        if (minutes < 10) { minutes = "0" + minutes; }
        if (seconds < 10) { seconds = "0" + seconds; }
        return hours + ':' + minutes + ':' + seconds;
    }

    $scope.closeNotesVideo = function () {
        var SData = myFactory.getData();

        var WatchedTime = video.currentTime;
        WatchedTime = document.getElementById('storedPauseTime').value;
        var total_video_time = video.duration;
        video.pause();
        video.currentTime = 0;
        NoteVideoService.recordVideoTime("/Home/PushProgressReport", {
            "vWatchedTime": WatchedTime, "category": "video", "subjectCode": SData.subjectCode, topicCode: SData.topicCode,
            "totalPage": video.duration, "attachmentID": attachmentID, "LDPId": SData.LDPId
        }).then(function (d) {
            if (d.data) {

            } else {
                alert("Sorry !! Error during record processing");
            }
        })
    }
});

app.controller('playNotesPPT', function ($scope, $rootScope, NoteVideoService, myFactory) {

    $scope.PPtURL = '';
    $rootScope.$on('playPPT', function (event, data) {

        $scope.pptFileName = data.fileName;
        $scope.attachmentID = data.attachmentID;
        $scope.PPtURL = data.UrlPPT;
        document.getElementById('pptFrame').src = data.UrlPPT;
    })
    $scope.startNotesPPT1 = function () {

    }

    $scope.closePPTVIewer = function () {
        var SData = myFactory.getData();
        NoteVideoService.recordVideoTime("/Home/PushProgressReport", {
            "vWatchedTime": 1, "category": "PPT", "subjectCode": SData.subjectCode, topicCode: SData.topicCode,
            "totalPage": 1, "attachmentID": $scope.attachmentID, "LDPId": SData.LDPId
        }).then(function (d) {
            if (d.data) {

            } else {
                alert("Sorry !! Error during record processing");
            }
        })

    }
});

app.controller('NotesPdf', function ($scope, $rootScope, NoteVideoService, myFactory) {
    let pdfDoc = null;
    let pageNum = 1;
    let pageRendering = false;
    let pageNumPending = null;
    $scope.totalPage = null;
    let scale = 1.0;
    const canvas = document.createElement("canvas");
    canvas.id = "pdf-canvas";
    const ctx = canvas.getContext("2d");
    //document.getElementById("pdf-container").style.display = "none";
    $scope.UrlPdf = '';
    $scope.$on('playPDF', function (event, data) {
        $scope.fileName = data.fileName;
        $scope.attachmentID = data.attachmentID;
        $scope.pdfCurrentPage = 1;
        $scope.UrlPdf = data.UrlPdf;
        if (data.attachmentData != undefined || data.attachmentData != null) {
            if (data.attachmentData.pdfProgress != 0) {
                $scope.pdfCurrentPage = parseInt(data.attachmentData.pdfProgress);
            }
        }
        $scope.toggleFullscreen(1);
    })

    function checkDevtools() {
        if (devtools.isOpen) {

            return true;
        }
    }

    //function to check the developer tools is open or not
    function RequestFullScreen(container) {

        if (document.fullscreenElement == null) {
            if (container.requestFullscreen) {
                container.requestFullscreen();
            } else if (container.mozRequestFullScreen) { // Firefox
                container.mozRequestFullScreen();
            } else if (container.webkitRequestFullscreen) { // Chrome, Safari, Opera
                container.webkitRequestFullscreen();
            } else if (container.msRequestFullscreen) { // IE/Edge
                container.msRequestFullscreen();
            }
        } else {
            if (document.exitFullscreen) {
                document.exitFullscreen();
            } else if (document.mozCancelFullScreen) { // Firefox
                document.mozCancelFullScreen();
            } else if (document.webkitExitFullscreen) { // Chrome, Safari, Opera
                document.webkitExitFullscreen();
            } else if (document.msExitFullscreen) { // IE/Edge
                document.msExitFullscreen();
            }
        }
    }


    function loadPdf(url) {
        console.log(url);
        //url = "https://glauniversity.in/Students/office_docs/GRADUATION/SEM_VI/eOGHwauy2BdmbhEklpJK6q3VLqO6T0FCAd0X0C9KRjmajbyL2vl4sPGUGKU.pdf";
        url = encodeURI(url); console.log(url)
        if ($scope.pdfCurrentPage != null || $scope.pdfCurrentPage != undefined || $scope.pdfCurrentPage != "" || $scope.pdfCurrentPage != 0 || $scope.pdfCurrentPage != '0') {
            pageNum = $scope.pdfCurrentPage;
        } else {
            pageNum = 1; // Reset the pageNum variable to 1
        }
        pdfjsLib.getDocument(url).promise.then((doc) => {
            $scope.totalPage = doc.numPages;
            pdfDoc = doc;
            renderPage(pageNum);
        });
    }

    function loadPdf2(url) {
        if ($scope.pdfCurrentPage != null || $scope.pdfCurrentPage != undefined || $scope.pdfCurrentPage != "" || $scope.pdfCurrentPage != 0 || $scope.pdfCurrentPage != '0') {
            pageNum = $scope.pdfCurrentPage;
        } else {
            pageNum = 1; // Reset the pageNum variable to 1
        }
        pdfjsLib.getDocument(url).promise.then((doc) => {
            $scope.totalPage = doc.numPages;
            pdfDoc = doc;
            renderPage(pageNum);
        });
    }

    function renderPage(num) {
        pageRendering = true;
        pdfDoc.getPage(num).then((page) => {
            const viewport = page.getViewport({ scale });
            canvas.height = viewport.height;
            canvas.width = viewport.width;

            const renderContext = {
                canvasContext: ctx,
                viewport,
            };

            page.render(renderContext).promise.then(() => {
                pageRendering = false;
                if (pageNumPending !== null) {
                    renderPage(pageNumPending);
                    pageNumPending = null;
                }
            });
        });
    }

    $scope.toggleFullscreen = function (buttonNumber) {
        //if (checkDevtools()) {
        //    alert("Close the Developer Tools Then Try Access");
        //    return;
        //}

        document.addEventListener('fullscreenchange', function (event) {
            var pdfContainer = document.getElementById('pdf-container1');
            if (!document.fullscreenElement && pdfContainer.style.display !== 'none') {
                //pdfContainer.style.display = 'none';
            }
        });
        document.addEventListener('contextmenu', event => event.preventDefault());

        document.addEventListener("keydown", function (event) {
            if (event.ctrlKey || event.key == "F1" || event.key == "F2" || event.key == "F3" || event.key == "F4" || event.key == "F5" || event.key == "F6" || event.key == "F7" || event.key == "F8" || event.key == "F9" || event.key == "F10" || event.key == "F11" || event.key == "F12" || event.key == "Meta" || event.keyCode == 91) {
                event.preventDefault();
            }
        });
        var container = document.getElementById("pdf-container1");

        if (buttonNumber === 'exit') {
            var SData = myFactory.getData();
            if (pageNum != undefined || pageNum != null || pageNum != '') {
                NoteVideoService.recordVideoTime("/Home/PushProgressReport", {
                    "vWatchedTime": pageNum,
                    "category": "PDF",
                    "subjectCode": SData.subjectCode,
                    "topicCode": SData.topicCode,
                    "totalPage": $scope.totalPage,
                    "attachmentID": $scope.attachmentID,
                    "totalAttachmentLength": SData.totalAttachmentLength,
                    "LDPId": SData.LDPId
                }).then(function (d) {
                    if (d.data) {
                        if (container.style.display === 'none') {
                            container.style.display = 'block';
                        } else {
                            container.style.display = "none";
                        }
                        RequestFullScreen(container);
                        return;
                    } else {
                        alert("Sorry !! Error during record processing"); return
                    }
                })
            }
        } else {
            if (container.style.display === 'none') {
                container.style.display = 'inline-block';
            } else {
                container.style.display = "none";
            }
            RequestFullScreen(container);
            if (buttonNumber === 1) {
                //const url = "/Notes/pdf/" + $scope.fileName; // Replace with the URL of the first PDF
                //const url = "/Notes/pdf/1688438813819.pdf";
                //loadPdf(url);
                console.log($scope.UrlPdf)
                loadPdf($scope.UrlPdf);
                const container = document.getElementById("pdf-container1");
                container.appendChild(canvas);
            } else if (buttonNumber === 2) {
                // const url = "/Notes/pdf/" + $scope.fileName; // Replace with the URL of the second PDF
                // loadPdf2(url);
                loadPdf2($scope.UrlPdf);
                const container = document.getElementById("pdf-container1");
                container.appendChild(canvas);
            }
        }
    }

    //$rootScope.$on("toggleFullScreen", function (event, data) {
    //    $scope.toggleFullscreen(data.buttonNumber);
    //});

    function queueRenderPage(num) {
        if (pageRendering) {
            pageNumPending = num;
        } else {
            renderPage(num);
        }
    }


    $scope.onPrevPage = function () {
        if (pageNum <= 1) {
            return;
        }
        pageNum--;
        queueRenderPage(pageNum);
    }

    $scope.onNextPage = function () {

        if (pageNum >= pdfDoc.numPages) {
            return;
        }
        pageNum++;
        queueRenderPage(pageNum);
    }
    $scope.zoomIn = function () {
        var canvasHeight = canvas.height;
        var ScreenHeight = window.screen.availHeight - 3;
        if (canvasHeight >= ScreenHeight) {
            return;
        }
        scale += 0.1;
        renderPage(pageNum);
    }

    $scope.zoomOut = function () {
        if (scale <= 0.2) {
            return;
        }
        scale -= 0.1;
        renderPage(pageNum);
    }
    window.addEventListener('keydown', handleKeyDown);
    function handleKeyDown(event) {
        switch (event.key) {
            case "ArrowLeft":
                $scope.onPrevPage();
                break;
            case "ArrowRight":
                $scope.onNextPage();
                break;
            case "+":
            case "ArrowUp":
                $scope.zoomIn();
                break;
            case "-":
            case "ArrowDown":
                $scope.zoomOut();
                break;
        }
    }

    $scope.closeNotesPDF = function (pageNumber) {
        var SData = myFactory.getData();

        NoteVideoService.recordVideoTime("/Home/PushProgressReport", { "vWatchedTime": pageNumber, "category": "PDF", "subjectCode": SData.subjectCode, topicCode: SData.topicCode }).then(function (d) {
            if (d.data) {

            } else {
                alert("Sorry !! Error during record processing");
            }
        })
    }

});

app.controller("NotesReport", ['$scope', function ($scope) {

    $scope.$on('eventBroadcastedName', function (event, data) {

        $scope.CourseReport = data;

        const xValues = ["PDF", "PPT", "Video"];
        const yValues = [data.pdfAttempted, data.pptProgress, data.watchedTime];
        const barColors = ["#fbbc05", "#34a853", "#4285f4"];
        //var ctx1 = document.getElementById("myChart").getContext("2d");
        new Chart("myChart", {
            type: "polarArea",
            data: {
                labels: xValues,
                datasets: [{
                    backgroundColor: barColors,
                    data: yValues
                }],
                hoverOffset: 4,

            },
            options: {
                legend: { display: true },
                title: {
                    display: true,
                    text: "Notes Report"
                }
            }
        });
    });

    $scope.refreshReport = function () {

        $scope.$on('eventBroadcastedName', function (event, data) {
            $scope.CourseReport = data;

        });
    }

}]);

app.controller("NotesVideosPopUpCont", function ($scope, NoteVideoService, myFactory, $rootScope) {
    $scope.$on('startNotesVideo', function (event, data) {
        NoteVideoService.recordVideoTime("/Home/PullVideoData", { "category": data.category, "subjectCode": data.subjectCode, "topicCode": data.topicCode, "LDPId": data.LDPId }).then(function (d) {

            if (d.data) {
                var tempData = d.data.filter((item) => (item.type == '.mp4'));
                myFactory.setData({ "category": data.category, "subjectCode": data.subjectCode, "topicCode": data.topicCode, "totalAttachmentLength": d.data.length, "LDPId": data.LDPId });
                $scope.videos = tempData;
            } else {
                alert("Sorry !! Error during record processing");
            }
        })
    })
    $scope.playVideo = function (fileName, attachmentId) {
        NoteVideoService.recordVideoTime('/Home/GetContent', { "attachmentId": attachmentId }).then(function (d) {
            if (d.data) {
                $rootScope.$broadcast("AttchmentID", { "attachmentId": attachmentId, "attachmentData": d.data[0], "VideoURL": fileName })
            } else {
                alert("Sorry !! Error during record processing");
            }
        })

    }


})

app.controller("NotesPDFPopUpCont", function ($scope, NoteVideoService, myFactory, $rootScope) {
    var SData = {};
    $scope.$on('startNotesPDF', function (event, data) {
        NoteVideoService.recordVideoTime("/Home/PullVideoData", { "category": data.category, "subjectCode": data.subjectCode, "topicCode": data.topicCode, "LDPId": data.LDPId }).then(function (d) {
            if (d.data) {
                var tempData = d.data.filter((item) => (item.type == '.pdf'));
                SData = myFactory.setData({ "category": data.category, "subjectCode": data.subjectCode, "topicCode": data.topicCode, "totalAttachmentLength": d.data.length, "LDPId": data.LDPId });
                $scope.pdfs = tempData;
            } else {
                alert("Sorry !! Error during record processing");
            }
        })
    })
    $scope.playPDF = function (fileName, attachmentID, url) {
        NoteVideoService.recordVideoTime('/Home/GetContent', { "attachmentId": attachmentID }).then(function (d) {
            if (d.data) {
                $rootScope.$broadcast('playPDF', { "fileName": fileName, "attachmentID": attachmentID, "data": SData, "attachmentData": d.data[0], "UrlPdf": url });
            } else {
                alert("Sorry !! Error during record processing");
            }
        })

    }

})
app.controller("NotesPPTPopUpCont", function ($scope, NoteVideoService, myFactory, $rootScope) {
    var SData = {};
    $scope.$on('startNotesPPT', function (event, data) {
        NoteVideoService.recordVideoTime("/Home/PullVideoData", { "category": data.category, "subjectCode": data.subjectCode, topicCode: data.topicCode, "LDPId": data.LDPId }).then(function (d) {
            if (d.data) {
                var tempData = d.data.filter((item) => (item.type == '.pptx'));
                SData = myFactory.setData({ "category": data.category, "subjectCode": data.subjectCode, "topicCode": data.topicCode, "totalAttachmentLength": d.data.length, "LDPId": data.LDPId });
                $scope.pptx = tempData
            } else {
                alert("Sorry !! Error during record processing");
            }
        })
    })
    $scope.playPPT = function (fileName, attachmentID, url) {
        $rootScope.$broadcast('playPPT', { "fileName": fileName, "attachmentID": attachmentID, "data": SData, "UrlPPT": url });
    }

})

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

app.controller("discussionForumBatchWise", function ($scope, NoteVideoService, myFactory, $rootScope) {
    var currentMsgData = {};
    $scope.discussionCom = {}
    var sendMessage = document.getElementById("chat-text-box"); // Here your text input element
    sendMessage.addEventListener("keyup", function (event) {
        if (event.keyCode === 13) { // 13 is the number of Enter key on keyboard
            event.preventDefault();
            document.getElementById("basic-addon1").click(); // Here your button 
        }
    })
    function scrollToEnd() {
        setTimeout(function () {
            var objDiv = document.getElementById("messageBox");
            objDiv.scrollTop = objDiv.scrollHeight;
        }, 100)
    }
    $scope.$on('discussionForumBatchWise', function (event, data) {
        $scope.chatLoader = true;
        currentMsgData = data;
        NoteVideoService.recordVideoTime('/Home/Communication', { "batchCode": currentMsgData.batchCode }).then(function (d) {
            if (d.data) {
                $scope.discussionCom = d.data;
                $scope.chatLoader = false;
                scrollToEnd();
            } else {
                $scope.chatLoader = false;
                alert("Sorry !! Error during record processing");
            }
        })
    })


    $scope.submitMessage = function (message) {
        if (message != "" || message != null || message != undefined) {
            NoteVideoService.recordVideoTime('/Home/SubmitMessage', { "msg": message, "batchCode": currentMsgData.batchCode }).then(function (d) {
                if (d.data.message == 'Success') {
                    $scope.chat.chatMessage = "";
                    $scope.discussionCom = d.data.chatSummary;
                    scrollToEnd();
                }
                else if (d.data.message == 'noMsg') {
                    swal("Message Can't be empty Or Type valid message.!").then(function (result) {
                        if (result)
                            document.getElementById("messageBox").focus();
                    })
                } else {
                    swal('Sorry !! Error during record Processing !')
                }
            })
        } else {
            swal("Message Can't be empty !")
        }
    }

});

app.controller("commCtrl", function ($scope, NoteVideoService, myFactory, $rootScope) {

    $scope.comm = [];
    $scope.discussionCom = {};
    $scope.Load = function () {
        var Path = "/MyAccount/Communication";
        var noP = "";
        var getData = myService.UserLogin(noP, Path);
        getData.then(function success(d) {
            $scope.comm = d.data;
            $scope.discussionCom[pIndex] = d.data;
        }, function error(d) {
            console.log("Error in AdvisorCommunication -> Load Function");
        });
        $("#load").hide();
    }

    // $scope.Load();


    $scope.$on('discussionForum', function (event, data) {


    });

    $scope.send = function () {
        if ($("#txt_msg").val() != "" && $("#txt_msg").val() != " ") {
            var Path = "/MyAccount/SendMessage";
            var noP = { text: $("#txt_msg").val() };
            var getData = myService.UserLogin(noP, Path);
            getData.then(function success(d) {
                $scope.comm = d.data;
                if (d.data === "ok") {
                    $("#txt_msg").val("");
                    $scope.Load();
                }
            }, function error(d) {
                console.log("Error in AdvisorCommunication -> send Function");
            });
        }
    }
    $scope.pullForum = function (flag) {
        if (flag) {
            $("#pull").hide();
            $("#push").show();
            $("#DiscussionForum").css("right", "0px")
        } else {
            $("#pull").show();
            $("#push").hide();
            $("#DiscussionForum").css("right", "-414px")
        }
    }
})

/*End note online stude section */

