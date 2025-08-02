document.addEventListener("DOMContentLoaded", () => {
  // Constants and DOM elements
  const arole = $("#Arole").val();
  const jtoken = $("#utoken").val();
  const APIURL = $("#APIURI").val();

  // Initialize UI components
  const initUI = () => {
    // DateTime pickers
    $("#startDate, #endDate, #VisitDate").datetimepicker({
      format: "DD-MM-yyyy HH:mm",
      icon: { time: "far fa-clock" },
    });

    // Select2 dropdowns
    $(".select2").select2();

    // DataTable
    const table = $("#DrasftTbl")
      .DataTable({
        responsive: true,
        lengthChange: false,
        autoWidth: false,
        ordering: false,
        buttons: ["copy", "csv", "excel", "pdf", "print"],
      })
      .buttons()
      .container()
      .appendTo("#DrasftTbl_wrapper .col-md-6:eq(0)");
  };

  // Form validations
  const setupValidations = () => {
    // FilterDate validation
    $("#FilterDate").validate({
      rules: {
        endDate: { greaterThan: "#startDate" },
      },
      errorElement: "span",
      errorPlacement: (error, element) => {
        error.addClass("invalid-feedback");
        element.closest(".form-group").append(error);
      },
      highlight: (element) => $(element).addClass("is-invalid"),
      unhighlight: (element) => $(element).removeClass("is-invalid"),
    });

    // Change status validation
    $("#changeStatus").validate({
      rules: { ddStatus: { required: true } },
      errorElement: "span",
      errorPlacement: (error, element) => {
        error.addClass("invalid-feedback");
        element.closest(".form-group").append(error);
      },
      highlight: (element) => $(element).addClass("is-invalid"),
      unhighlight: (element) => $(element).removeClass("is-invalid"),
    });

    // Assign form validation
    $("#assignForm").validate({
      rules: { ddAssgin: { required: true } },
      errorElement: "span",
      errorPlacement: (error, element) => {
        error.addClass("invalid-feedback");
        element.closest(".form-group").append(error);
      },
      highlight: (element) => $(element).addClass("is-invalid"),
      unhighlight: (element) => $(element).removeClass("is-invalid"),
    });

    // Create service form validation
    $("#creatServiceForm").validate({
      rules: {
        ddBranch: { required: true },
        ddtechnicain: { required: true },
        ddVistType: { required: true },
        VisitDate: { required: true },
      },
      errorElement: "span",
      errorPlacement: (error, element) => {
        error.addClass("invalid-feedback");
        element.closest(".form-group").append(error);
      },
      highlight: (element) => $(element).addClass("is-invalid"),
      unhighlight: (element) => $(element).removeClass("is-invalid"),
    });
  };

  // Event handlers
  const setupEventHandlers = () => {
    // Date filter actions
    $("body")
      .on("click", "#DateSearch", () => {
        if ($("#FilterDate").valid()) {
          $("#actionType").val("filter");
          $("#FilterDate").submit();
        }
      })
      .on("click", "#DateReset", () => {
        $("#startDate, #endDate").val("");
        $("#FilterDate").validate().cancelSubmit = true;
        $("#actionType").val("reset");
        $("#FilterDate").submit();
      });

    // Status change actions
    let statusChangeElements = {};
    $("body")
      .on("click", ".changeStatus", function () {
        const ticketId = $(this).attr("ticketid");
        $(".statusTicketId").text(ticketId);
        $("#changeStatusServiceId").val(ticketId);

        statusChangeElements = {
          row: $(this).closest("tr"),
          badge: $(this).closest("td").prev("td").find("span"),
        };
      })
      .on("click", "#doChangeStatus", () =>
        changeTheStatus($("#ddStatus").val(),statusChangeElements)
      )
      .on("click", ".closeTicket", function () {
        $("#changeStatusServiceId").val($(this).attr("ticketid"));
        statusChangeElements.row = $(this).closest("tr");
        changeTheStatus("7",statusChangeElements);
      });

    // Assign user actions

    let assignElements = {
      row: null,
      cell: null,
    };
    var objAssgin;
    let obj;
    $("body")
      .on("click", ".assginUser", function () {
        const ticketId = $(this).attr("ticketid");
        $("#assginTicketId").text(ticketId);
        $("#assginServiceId").val(ticketId);

        obj = $(this).parents('div').parents('div').parents('td').parents('tr');
        objAssgin = $(this).parents('div').parents('div').parents('td').prev('td').prev('td').prev('td');
        

      })
      .on("click", "#doAssignUser", () => {
        if ($("#assignForm").valid()) {
          assignUser(objAssgin);
        }
      });

    // Create service actions
    $("body")
      .on("click", ".createService", function () {
        const ticketId = $(this).attr("ticketid");
        const companyid = $(this).attr("companyid");
        $("#assginTicketId").text(ticketId);
        $("#createServiceId").val(ticketId);

        getCompanyBranch(companyid);
        getTechnicians();
      })
      .on("click", "#docreateaservice", () => {
        if ($("#creatServiceForm").valid()) {
          createService();
        }
      });
  };

  // Status badge CSS mapping
  const statusCase = (id) => {
    const statusClasses = {
      1: "badge badge-purple",
      2: "badge badge-Lightblue",
      3: "badge badge-warning",
      4: "badge badge-dark",
      5: "badge badge-danger",
      6: "badge badge-orang",
      8: "badge badge-blue",
    };
    return statusClasses[id] || "";
  };

  // AJAX functions
  const ajaxRequest = async (url, data = {}, method = "POST") => {
    try {
      const response = await $.ajax({
        type: method,
        url,
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(data),
        headers: {
          RequestVerificationToken: $(
            'input:hidden[name="__RequestVerificationToken"]'
          ).val(),
        },
      });
      return response;
    } catch (error) {
      if (error.status === 401) {
        window.location.href = "Index";
      }
      alert("Error: something went wrong please try again later");
      throw error;
    }
  };

  const changeTheStatus = async (statusId,statusChangeElements) => {
    
    const url = `tickets?handler=ChangeStatus&id=${$(
      "#changeStatusServiceId"
    ).val()}&statusId=${statusId}`;

    try {
      await ajaxRequest(url);

      if (statusId !== "7") {
        $("#changestatusclose").click();
        const newCss = statusCase(statusId);
        statusChangeElements.badge
          .attr("class", newCss)
          .text($("#ddStatus option:selected").text());
        toastr.success("Status changed successfully.");
      } else {
        statusChangeElements.row.remove();
        toastr.success(
          "The ticket closed and moved to closed tickets successfully."
        );
        window.location.href = "tickets";
      }
    } catch (error) {
      console.error("Error changing status:", error);
    }
  };

  const assignUser = async (objAssgin) => {
    // if (!assignElements.cell) {
    //   console.error("Assignment elements not initialized");
    //   return;
    // }

    const url = `tickets?handler=Assign&id=${$(
      "#assginServiceId"
    ).val()}&userId=${$("#ddAssgin").val()}`;

    try {
      await ajaxRequest(url);
      $("#assignClose").click();
       objAssgin.html($("#ddAssgin option:selected").text())
      
    //   assignElements.cell.text($("#ddAssgin option:selected").text());
      toastr.success("Ticket assigned successfully.");
    } catch (error) {
      console.error("Error assigning user:", error);
      toastr.error("Failed to assign ticket.");
    }
  };
  const createService = async () => {
    const VisitPlanedTime = moment(
      $("#VisitDate").val(),
      "DD-MM-yyyy HH:mm"
    ).format("yyyy-MM-D HH:mm");
    const branchId = $("#ddBranch").val();
    const technicainId = $("#ddtechnicain").val();
    const SiteVistTypeId = $("#ddVistType").val();

    const url =
      `tickets?handler=CreateService&id=${$("#createServiceId").val()}` +
      `&branchId=${branchId}&technicainId=${technicainId}` +
      `&SiteVistTypeId=${SiteVistTypeId}&VisitPlanedTime=${VisitPlanedTime}`;

    try {
      await ajaxRequest(url);
      $("#createserviceClose").click();
      toastr.success("Service created successfully.");
      window.location.href = "tickets";
    } catch (error) {
      console.error("Error creating service:", error);
    }
  };

  // Data fetching functions
  const fetchData = async (endpoint, data = {}, method = "POST") => {
    try {
      const response = await $.ajax({
        type: method,
        url: APIURL + endpoint,
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(data),
        headers: {
          RequestVerificationToken: $(
            'input:hidden[name="__RequestVerificationToken"]'
          ).val(),
          Authorization: "Bearer " + jtoken,
        },
      });
      return typeof response === "string" ? JSON.parse(response) : response;
    } catch (error) {
      console.error(`Error fetching data from ${endpoint}:`, error);
      throw error;
    }
  };

  const getCompanyBranch = async (companyId) => {
    try {
      const data = await fetchData("branch/companybranchs", {
        companyid: parseInt(companyId),
      });
      populateDropdown(
        "#ddBranch",
        data,
        window.i18n?._Select_Branch,
        "branchName",
        "branchId"
      );
    } catch {
      $("#ddBranch").html('<option value="">Data Not Loaded...</option>');
    }
  };

  const getTechnicians = async () => {
    try {
      const data = await fetchData("user/getalltechnicain", {}, "GET");
      populateDropdown(
        "#ddtechnicain",
        data,
        window.i18n?._Select_Technician,
        (item) => `${item.firstName} ${item.lastname}`,
        "userId"
      );
    } catch {
      $("#ddtechnicain").html('<option value="">Data Not Loaded...</option>');
    }
  };

  const populateDropdown = (selector, data, defaultText, textFn, valueKey) => {
    const $select = $(selector).html(
      `<option value="">${defaultText}</option>`
    );

    data.forEach((item) => {
      const text = typeof textFn === "function" ? textFn(item) : item[textFn];
      const value = item[valueKey];
      $select.append(`<option value="${value}">${text}</option>`);
    });
  };

  // Initialize everything
  const init = () => {
    initUI();
    setupValidations();
    setupEventHandlers();
  };

  init();
});
