import { populate } from './utils.js';

export function initDynamicItems() {
    let items = [];
    let loadedCount = parseInt($('#materialcount').val(), 10);
    let allOptions = '';
    let removedElem;

    for (let i = 0; i < loadedCount; i++) items.push(i);
    $('#itemsids').val(items);

    $('body').on('click', '#addItem', () => {
        loadedCount++;
        items.push(loadedCount);
        $('#itemsids').val(items);
        $('#AddItemMessage, #errorMessage').text('');
        createElement(loadedCount, allOptions);
    });

    $('body').on('click', '.removeitem', function () {
        const elemId = parseInt($(this).attr('elemno'), 10);
        removedElem = $(`div[qoutedetialsid="${elemId}"]`);
        items = items.filter(id => id !== elemId);
        $('#itemsids').val(items);
        if (!items.length) $('#AddItemMessage').text('Get Started by adding items');
        removedElem.remove();
    });

    loadMaterials();

    function loadMaterials() {
        $.ajax({
            url: $('#APIURI').val() + "data/getmaterials",
            type: 'GET',
            dataType: 'json',
            async: false,
            success: (data) => {
                const materials = Array.isArray(data) ? data : JSON.parse(data);
                $('.materialLoad').append('<option value="">Select Materials ...</option>');
                allOptions = materials.map(m => {
                    const text = $.trim(m.materialName);
                    const val = m.materialId;
                    populate(text, val, '.materialLoad');
                    return `<option value="${val}">${text}</option>`;
                }).join('');
            },
            error: (xhr) => {
                if (xhr.status === 401) window.location.href = 'Index';
                $('.materialLoad').append('<option>Data Not Loaded</option>');
            }
        });
    }

    function createElement(id, options) {
        const html = `
      <div class="row" id="item${id}" qoutedetialsid="${id}">
        <fieldset class="form-group border p-3">
          <div class="row">
            <div class="col-md-3">
              <label>- Material</label>
              <select name="Material${id}" id="Material${id}" class="form-control select2 materialLoad" required>
                <option value="">Select  Materials   ...</option>${options}
              </select>
            </div>
            <div class="col-md-3">
              <label>Price</label>
              <input type="text" class="form-control priceClass" name="price${id}" id="Price${id}" placeholder="Enter Price" />
            </div>
            <div class="col-md-3">
              <label>Qty</label>
              <input type="text" class="form-control qtyClass" name="Qty${id}" id="Qty${id}" placeholder="Enter Qty" />
            </div>
            <div class="col-md-3" style="padding: 20px; float:right">
              <button type="button" class="btn btn-default removeitem" elemno="${id}" qoutedetialsid="${id}">
                <i class="fa-solid fa-xmark"></i>
              </button>
            </div>
            <div class="col-md-12">
              <label>Description</label>
              <textarea class="form-control descClass" name="description${id}" id="description${id}" rows="3"></textarea>
            </div>
          </div>
        </fieldset>
      </div>
    `;
        $('#allElementHolder').append(html);
        $(`#Material${id}`).select2();
    }
}
