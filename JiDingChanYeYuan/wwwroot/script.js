$(document).ready(function() {
    console.log("页面初始化完成");

    if (window.location.protocol === 'file:') {
        alert("警告：您正在通过文件协议直接打开 HTML。这会导致 API 请求失败。请通过后端服务地址访问页面。");
    }

    const $modal = $('#reservation-modal');
    
    // 加载首页数据
    loadHomeMachines();

    // --- 1. 点击机器卡片逻辑 ---
    $(document).on('click', '.machine-card', function() {
        const $card = $(this);
        const machineId = $card.data('id');
        const machineName = $card.data('name');
        const statusText = $card.data('status');
        
        console.log("Clicked machine:", machineName, "ID:", machineId, "Status:", statusText);

        // 只有状态是“可预约”才能进行下一步
        if (statusText === '可预约') {
            openModal(machineId, machineName);
        } else {
            alert(`该机器当前状态为【${statusText}】，暂时不可用`);
        }
    });

    // 加载首页机器列表
    async function loadHomeMachines() {
        const $grid = $('#home-machine-grid');
        if ($grid.length === 0) return;

        try {
            const response = await axios.get('/Machine/GetAllMachines');
            const machines = response.data;
            $grid.empty();

            if (!machines || machines.length === 0) {
                $grid.append('<p style="grid-column: 1/-1; text-align: center; padding: 20px;">数据库中暂无机器数据</p>');
                return;
            }

            machines.forEach(machine => {
                let statusClass = 'available';
                if (machine.status === '不可预约') statusClass = 'fault';
                if (machine.status === '维护中') statusClass = 'in-use';
                if (machine.status === '已预订') statusClass = 'idle';

                const cardHtml = `
                    <div class="machine-card" data-id="${machine.id}" data-name="${machine.name}" data-status="${machine.status}">
                        <div class="machine-info">
                            <h2>${machine.name}</h2>
                            <span class="status-tag ${statusClass}">${machine.status}</span>
                        </div>
                        <div class="status-dot ${statusClass}"></div>
                    </div>
                `;
                $grid.append(cardHtml);
            });
        } catch (error) {
            console.error("加载首页机器失败:", error);
            $grid.empty();
            let errorDetail = error.message;
            if (error.response) {
                errorDetail = `服务器返回错误 (${error.response.status})`;
            }
            $grid.append(`<p style="grid-column: 1/-1; text-align: center; color: #ff4d4d; padding: 20px;">加载失败: ${errorDetail}</p>`);
        }
    }

    // --- 2. 蒙版控制函数 ---
    function openModal(id, name) {
        $('#modal-machine-name').text(name).data('id', id);
        $modal.addClass('visible');
        $('body').css('overflow', 'hidden'); // 禁止背景滚动
    }

    function closeModal() {
        $modal.removeClass('visible');
        $('body').css('overflow', ''); // 恢复背景滚动
        // 重置表单
        $('#reservation-form')[0].reset();
    }

    // --- 3. 按钮点击事件 ---
    $('#modal-back-btn').on('click', function(e) {
        e.preventDefault();
        closeModal();
    });

    $('#modal-cancel-btn').on('click', function(e) {
        e.preventDefault();
        closeModal();
    });

    // 点击蒙版背景关闭
    $modal.on('click', function(event) {
        if ($(event.target).is($modal)) {
            closeModal();
        }
    });

    // --- 5. 机台管理蒙版逻辑 ---
    const $mgmtModal = $('#mgmt-modal');
    const $recordMgmtModal = $('#record-mgmt-modal');
    const $calendarDetailModal = $('#calendar-detail-modal'); // 预约详情蒙版
    const CURRENT_USER_ID = 1; // 当前登录用户ID（暂时写死）

    // 点击机台管理按钮
    $('.btn-orange').on('click', function() {
        openMgmtModal();
    });

    // 点击记录管理按钮
    $('#record-mgmt-btn').on('click', function() {
        openRecordMgmtModal();
    });

    // 统一处理模态框中的标签页切换
    // 切换机台管理弹窗中的标签页
    function switchMgmtTab(tabId) {
        const $modal = $mgmtModal;
        const $btn = $modal.find(`.tab-btn[data-tab="${tabId}"]`);
        
        $modal.find('.tab-btn').removeClass('active');
        $btn.addClass('active');

        $modal.find('.tab-pane').removeClass('active');
        $modal.find(`#${tabId}`).addClass('active');

        // 如果切换到状态列表页，刷新数据
        if (tabId === 'status-tab') {
            loadAllMachines();
        }
    }

    // 机台管理弹窗标签页点击事件
    $(document).on('click', '.modal-content .tab-btn', function() {
        const tabId = $(this).data('tab');
        const $modal = $(this).closest('.modal-overlay');
        
        // 如果是机台管理弹窗，使用专门的切换函数
        if ($modal.is($mgmtModal)) {
            switchMgmtTab(tabId);
        } else {
            // 通用的标签切换逻辑
            $modal.find('.tab-btn').removeClass('active');
            $(this).addClass('active');
            $modal.find('.tab-pane').removeClass('active');
            $modal.find(`#${tabId}`).addClass('active');
        }
    });

    function openMgmtModal() {
        $mgmtModal.addClass('visible');
        $('body').css('overflow', 'hidden');
        // 初始化第一个标签页
        $mgmtModal.find('.tab-btn').removeClass('active').first().addClass('active');
        $mgmtModal.find('.tab-pane').removeClass('active').first().addClass('active');
        loadAllMachines();
    }

    function closeMgmtModal() {
        $mgmtModal.removeClass('visible');
        $('body').css('overflow', '');
        $('#add-machine-form')[0].reset();
        // 关闭时确保首页数据是最新的
        loadHomeMachines();
    }

    // --- 记录管理逻辑 ---
    function openRecordMgmtModal() {
        $recordMgmtModal.addClass('visible');
        $('body').css('overflow', 'hidden');
        // 初始化标签页
        $recordMgmtModal.find('.tab-btn').removeClass('active').first().addClass('active');
        $recordMgmtModal.find('.tab-pane').removeClass('active').first().addClass('active');
        // 加载初始数据（前端演示）
        updateRecordStats();
        loadRecordList('damage', 'all');
        loadRecordList('borrow', 'all');
    }

    function closeRecordMgmtModal() {
        $recordMgmtModal.removeClass('visible');
        $('body').css('overflow', '');
    }

    // 更新统计数据
    async function updateRecordStats() {
        try {
            // 获取所有损坏记录来计算统计信息
            const damageResponse = await axios.get('/PartDamage/GetAllPartDamage');
            const damageRecords = damageResponse.data || [];
            
            const damageTotal = damageRecords.length;
            const damageUnrestored = damageRecords.filter(r => !r.isRestored).length;
            const damageRestored = damageRecords.filter(r => r.isRestored).length;

            $('#damage-total-count').text(damageTotal);
            $('#damage-unrestored-count').text(damageUnrestored);
            $('#damage-restored-count').text(damageRestored);

            // 获取所有借用记录来计算统计信息
            const borrowResponse = await axios.get('/PartBorrow/GetAllPartBorrow');
            const borrowRecords = borrowResponse.data || [];

            const borrowTotal = borrowRecords.length;
            const borrowUnreturned = borrowRecords.filter(r => !r.isReturned).length;
            const borrowReturned = borrowRecords.filter(r => r.isReturned).length;

            $('#borrow-total-count').text(borrowTotal);
            $('#borrow-unreturned-count').text(borrowUnreturned);
            $('#borrow-returned-count').text(borrowReturned);
        } catch (error) {
            console.error("更新统计数据失败:", error);
        }
    }

    // 加载记录列表
    async function loadRecordList(type, filter) {
        const $list = type === 'damage' ? $('#damage-record-list') : $('#borrow-record-list');
        $list.empty();
        $list.append('<p style="text-align: center; color: var(--text-color-light); padding: 2rem;"><i class="fas fa-spinner fa-spin"></i> 加载中...</p>');

        try {
            let apiUrl = '';
            if (type === 'damage') {
                apiUrl = '/PartDamage/GetAllPartDamage';
                if (filter === 'unrestored') {
                    apiUrl = '/PartDamage/GetUnrestoredPartDamage';
                } else if (filter === 'restored') {
                    apiUrl = '/PartDamage/GetRestoredPartDamage';
                }
            } else {
                apiUrl = '/PartBorrow/GetAllPartBorrow';
                if (filter === 'unreturned') {
                    apiUrl = '/PartBorrow/GetUnreturnedPartBorrow';
                } else if (filter === 'returned') {
                    apiUrl = '/PartBorrow/GetReturnedPartBorrow';
                }
            }

            const response = await axios.get(apiUrl);
            const data = response.data || [];
            
            $list.empty();

            if (data.length === 0) {
                $list.append('<p style="text-align: center; color: var(--text-color-light); padding: 2rem;">暂无相关记录</p>');
                return;
            }

            data.forEach(item => {
                if (type === 'damage') {
                    const statusText = item.isRestored ? '已还原' : '未还原';
                    const statusClass = item.isRestored ? 'status-restored' : 'status-unrestored';
                    
                    // 格式化日期
                    const dateStr = item.damageDate ? new Date(item.damageDate).toLocaleDateString() : '未知';
                    
                    let html = `
                        <div class="record-item ${!item.isRestored ? 'clickable-record' : ''}" 
                             data-id="${item.id}" 
                             data-type="damage" 
                             data-restored="${item.isRestored}"
                             title="${!item.isRestored ? '双击进行还原' : ''}">
                            <div class="record-item-header">
                                <span class="record-item-title">${item.machineName || '未知机台'} - ${item.partName}</span>
                                <span class="record-item-status ${statusClass}">${statusText}</span>
                            </div>
                            <div class="record-item-details">
                                <div class="record-detail-item"><i class="fas fa-user"></i> 报告人: ${item.reporter}</div>
                                <div class="record-detail-item"><i class="fas fa-calendar-alt"></i> 日期: ${dateStr}</div>
                            </div>
                            ${!item.isRestored ? '' : `
                            <div class="record-item-footer" style="margin-top: 0.5rem; padding-top: 0.5rem; border-top: 1px dashed #eee; font-size: 0.85rem; color: #666;">
                                <div><i class="fas fa-check-circle"></i> 还原日期: ${item.restoredDate ? new Date(item.restoredDate).toLocaleDateString() : '未记录'}</div>
                                ${item.restoreNotes ? `<div><i class="fas fa-sticky-note"></i> 备注: ${item.restoreNotes}</div>` : ''}
                            </div>
                            `}
                        </div>
                    `;
                    $list.append(html);
                } else {
                    const statusText = item.isReturned ? '已归还' : '未归还';
                    const statusClass = item.isReturned ? 'status-restored' : 'status-unrestored';
                    
                    // 格式化日期
                    const expectedDateStr = item.expectedReturnDate ? new Date(item.expectedReturnDate).toLocaleDateString() : '未知';
                    const actualDateStr = item.actualReturnDate ? new Date(item.actualReturnDate).toLocaleDateString() : '未归还';
                    
                    let html = `
                        <div class="record-item ${!item.isReturned ? 'clickable-record' : ''}" 
                             data-id="${item.id}" 
                             data-type="borrow" 
                             data-returned="${item.isReturned}"
                             title="${!item.isReturned ? '双击进行归还' : ''}">
                            <div class="record-item-header">
                                <span class="record-item-title">${item.machineName || '未知机台'} - ${item.partName} (${item.partNumber || 'x1'})</span>
                                <span class="record-item-status ${statusClass}">${statusText}</span>
                            </div>
                            <div class="record-item-details">
                                <div class="record-detail-item"><i class="fas fa-user"></i> 借用人: ${item.borrower}</div>
                                <div class="record-detail-item"><i class="fas fa-calendar-alt"></i> 预计归还: ${expectedDateStr}</div>
                            </div>
                            <div class="record-item-footer" style="margin-top: 0.5rem; padding-top: 0.5rem; border-top: 1px dashed #eee; font-size: 0.85rem; color: #666;">
                                <div><i class="fas fa-info-circle"></i> 原因: ${item.reason || '无'}</div>
                                ${item.isReturned ? `<div><i class="fas fa-check-circle"></i> 实际归还: ${actualDateStr}</div>` : ''}
                                ${item.returnNotes ? `<div><i class="fas fa-sticky-note"></i> 备注: ${item.returnNotes}</div>` : ''}
                            </div>
                        </div>
                    `;
                    $list.append(html);
                }
            });
        } catch (error) {
            console.error("加载记录列表失败:", error);
            $list.empty();
            $list.append('<p style="text-align: center; color: #ff4d4d; padding: 2rem;">加载失败，请检查网络或后端服务</p>');
        }
    }

    // 统计项点击事件
    $(document).on('click', '.stat-item', function() {
        const $pane = $(this).closest('.tab-pane');
        const type = $pane.attr('id') === 'damage-record-tab' ? 'damage' : 'borrow';
        const filter = $(this).data('filter');

        $pane.find('.stat-item').removeClass('active');
        $(this).addClass('active');

        loadRecordList(type, filter);
    });

    // 双击记录项进行还原/归还
    $(document).on('dblclick', '.record-item', async function() {
        const $item = $(this);
        const id = $item.data('id');
        const type = $item.data('type');
        const isRestored = $item.data('restored');
        const isReturned = $item.data('returned');

        if (type === 'damage') {
            if (isRestored) return;
            
            const restoreNotes = prompt('请输入还原备注：', '已还原');
            if (restoreNotes !== null) {
                try {
                    // 调用还原 API
                    const response = await axios.post(`/PartDamage/RestorePartDamage?id=${id}&restoreNotes=${encodeURIComponent(restoreNotes)}`);
                    if (response.status === 200) {
                        alert('还原成功！');
                        // 刷新统计和列表
                        updateRecordStats();
                        const filter = $('.tab-pane.active .stat-item.active').data('filter') || 'all';
                        loadRecordList('damage', filter);
                    }
                } catch (error) {
                    console.error("还原失败:", error);
                    alert('还原失败，请检查网络或后端服务');
                }
            }
        } else if (type === 'borrow') {
            if (isReturned) return;

            const returnNotes = prompt('请输入归还备注：', '按期归还');
            if (returnNotes !== null) { // 用户没有点击取消
                try {
                    // 调用归还 API
                    const response = await axios.post(`/PartBorrow/ReturnPart?id=${id}&ReturnNotes=${encodeURIComponent(returnNotes)}`);
                    if (response.status === 200) {
                        alert('归还成功！');
                        // 刷新统计和列表
                        updateRecordStats();
                        const filter = $('.tab-pane.active .stat-item.active').data('filter') || 'all';
                        loadRecordList('borrow', filter);
                    }
                } catch (error) {
                    console.error("归还失败:", error);
                    alert('归还失败，请检查网络或后端服务');
                }
            }
        }
    });

    $('.mgmt-back-btn, .mgmt-cancel-btn').on('click', function() {
        closeMgmtModal();
    });

    $('#record-mgmt-back-btn').on('click', function() {
        closeRecordMgmtModal();
    });

    // 点击背景关闭记录管理蒙版
    $recordMgmtModal.on('click', function(event) {
        if ($(event.target).is($recordMgmtModal)) {
            closeRecordMgmtModal();
        }
    });

    // 加载所有机器状态
    async function loadAllMachines() {
        console.log("正在加载管理页面机器列表...");
        try {
            const response = await axios.get('/Machine/GetAllMachines');
            const machines = response.data;
            const $list = $('#mgmt-machine-list');
            $list.empty();

            if (!machines || machines.length === 0) {
                $list.append('<p style="text-align: center; padding: 20px;">数据库中暂无机器数据</p>');
                return;
            }

            machines.forEach(machine => {
                const card = `
                    <div class="mgmt-machine-card" data-id="${machine.id}">
                        <button class="delete-btn" data-id="${machine.id}" data-name="${machine.name}" title="删除机器">
                            <i class="fas fa-times"></i>
                        </button>
                        <h3>${machine.name}</h3>
                        <div class="status-group">
                            <label>当前状态</label>
                            <select class="status-select" data-id="${machine.id}">
                                <option value="可预约" ${machine.status === '可预约' ? 'selected' : ''}>可预约</option>
                                <option value="不可预约" ${machine.status === '不可预约' ? 'selected' : ''}>不可预约</option>
                                <option value="维护中" ${machine.status === '维护中' ? 'selected' : ''}>维护中</option>
                                <option value="已预订" ${machine.status === '已预订' ? 'selected' : ''}>已预订</option>
                            </select>
                        </div>
                    </div>
                `;
                $list.append(card);
            });
        } catch (error) {
            console.error("加载机器列表失败:", error);
            const $list = $('#mgmt-machine-list');
            $list.empty();
            $list.append(`<p style="color: #ff4242ff; text-align: center; padding: 20px;">加载失败: ${error.message}</p>`);
        }
    }

    // 状态变更事件
    $(document).on('change', '.status-select', async function() {
        const machineId = $(this).data('id');
        const newStatus = $(this).val();
        
        if (!machineId) return;

        console.log(`正在请求更新机器 ${machineId} 状态为: ${newStatus}`);
        
        try {
            // 对应 MachineController-UpdateMachine 接口
            // 注意：UpdateMachine 的路由是 [HttpPut("{id}")]，参数还包含 string status
            // 根据 Controller 定义：public async Task<IActionResult> UpdateMachine(int id, string status)
            const response = await axios.put(`/Machine/UpdateMachine/${machineId}?status=${encodeURIComponent(newStatus)}`);
            
            if (response.status === 200) {
                console.log("状态更新成功");
                // 实时刷新首页机器状态（从 API 获取最新数据）
                loadHomeMachines();
                // 可选：添加一个小提示，例如在卡片上闪烁一下绿色
                $(this).closest('.mgmt-machine-card').css('border-color', '#28a745');
                setTimeout(() => {
                    $(this).closest('.mgmt-machine-card').css('border-color', '');
                }, 1000);
            }
        } catch (error) {
            console.error("更新状态失败:", error);
            alert('更新状态失败，请检查权限或后端连接。');
            // 失败后刷新列表以恢复正确状态
            loadAllMachines();
        }
    });

    // 删除机器事件
    $(document).on('click', '.delete-btn', async function(e) {
        e.stopPropagation(); // 防止触发卡片点击（虽然目前管理卡片没有点击事件，但为了保险）
        
        const machineId = $(this).data('id');
        const machineName = $(this).data('name');
        
        if (!machineId) return;

        const confirmed = confirm(`确定要删除机器“${machineName}”吗？此操作不可撤销。`);
        if (!confirmed) return;

        try {
            console.log(`正在请求删除机器 ${machineId}`);
            const response = await axios.delete(`/Machine/DeleteMachine/${machineId}`);
            
            if (response.status === 200) {
                alert('机器删除成功！');
                // 刷新管理列表和首页列表
                loadAllMachines();
                loadHomeMachines();
            }
        } catch (error) {
            console.error("删除机器失败:", error);
            let errorMsg = '删除失败：';
            if (error.response) {
                errorMsg += typeof error.response.data === 'string' ? error.response.data : (error.response.statusText || '服务器错误');
            } else {
                errorMsg += error.message;
            }
            alert(errorMsg);
        }
    });

    // 新增设备表单提交
    $('#add-machine-form').on('submit', async function(e) {
        e.preventDefault();
        const machineData = {
            name: $('#add-machine-name').val(),
            status: $('#add-machine-status').val()
        };

        try {
            await axios.post('/Machine/CreateMachine', machineData);
            alert('设备新增成功！');
            loadHomeMachines();
            switchMgmtTab('status-tab');
        } catch (error) {
            console.error("新增设备失败:", error);
            alert('新增失败，请检查后端接口。');
        }
    });

    // 点击背景关闭机台管理蒙版
    $mgmtModal.on('click', function(event) {
        if ($(event.target).is($mgmtModal)) {
            closeMgmtModal();
        }
    });

    // --- 4. 表单提交处理 (Axios 异步请求) ---
    $('#reservation-form').on('submit', async function(event) {
        event.preventDefault();
        
        const timeSlot = $('#modal-time-slot').val();

        // 构造符合 CreateReservation DTO 的数据对象
        const reservationData = {
            machineId: $('#modal-machine-name').data('id'),
            employeeId: 1,
            customerName: $('#modal-customer-name').val(),
            reservationDate: $('#modal-date').val(),
            timeSlot: timeSlot,
            userName: $('#modal-user-name').val(),
            purpose: $('#modal-purpose').val()
        };

        console.log("正在发送预约请求...", reservationData);
        
        try {
            // 1. 冲突检测
            console.log("正在检测预约冲突...");
            const checkResponse = await axios.post('/Reservation/CheckConflict', {
                machineId: reservationData.machineId,
                date: reservationData.reservationDate,
                timeSlot: reservationData.timeSlot
            });
            
            const conflicts = checkResponse.data;
            if (conflicts && conflicts.length > 0) {
                const confirmed = confirm(`当前机器预约日期时间段存在冲突：\n${conflicts.join('\n')}\n是否要继续预约？`);
                if (!confirmed) {
                    console.log("用户取消了冲突的预约");
                    return;
                }
            }

            // 2. 提交预约
            console.log("正在提交最终预约数据:", reservationData);
            const response = await axios.post('/Reservation/Create', reservationData);
            
            console.log("服务器响应:", response.data);
            alert('预约成功！');
            loadHomeMachines(); // 刷新首页机器状态
            closeModal();
        } catch (error) {
            console.error("请求失败详情:", error);
            
            let errorMsg = '预约失败：';
            if (error.response) {
                // 服务器返回了错误（4xx, 5xx）
                console.error("状态码:", error.response.status);
                console.error("错误数据:", error.response.data);
                
                if (typeof error.response.data === 'string') {
                    errorMsg += error.response.data;
                } else if (error.response.data && error.response.data.errors) {
                    // 处理 ASP.NET Core 模型验证错误
                    errorMsg += Object.values(error.response.data.errors).flat().join('\n');
                } else {
                    errorMsg += '服务器内部错误 (状态码: ' + error.response.status + ')';
                }
            } else if (error.request) {
                // 请求已发出但未收到响应（如后端未启动或跨域问题）
                errorMsg += '无法连接到服务器，请确保后端项目已启动并检查跨域配置。';
            } else {
                errorMsg += error.message;
            }
            
            alert(errorMsg);
        }
    });

    const $calendarModal = $('#calendar-modal');
    const $calendarTitle = $('#calendar-modal .modal-header h2');
    const $calendarGrid = $('#calendar-grid');
    const calendarState = {
        year: new Date().getFullYear(),
        month: new Date().getMonth(),
        selectedYmd: null
    };
    let calendarReservations = {};
    const restorationState = {
        year: new Date().getFullYear(),
        month: new Date().getMonth(),
        selectedYmd: null
    };
    let restorationDays = {};
    let calendarView = 'reservation';
    let calendarRetryAction = null;

    function formatYmd(date) {
        const y = date.getFullYear();
        const m = String(date.getMonth() + 1).padStart(2, '0');
        const d = String(date.getDate()).padStart(2, '0');
        return `${y}-${m}-${d}`;
    }

    function setCalendarTitle(year, month) {
        const mm = String(month + 1).padStart(2, '0');
        $('#calendar-title').text(`${year}年${mm}月`);
    }

    function setCalendarHeader(view) {
        $calendarTitle.text(view === 'reservation' ? '预约日历' : '复原日历');
    }

    function setCalendarToggle(view) {
        $('.calendar-toggle-btn').removeClass('active');
        $(`.calendar-toggle-btn[data-calendar-view="${view}"]`).addClass('active');
    }

    function setCalendarLoading() {
        $calendarGrid.html('<div class="calendar-feedback"><div class="calendar-spinner"></div><div>加载中...</div></div>');
    }

    function setCalendarError(message) {
        $calendarGrid.html(`<div class="calendar-feedback calendar-error"><div>${message}</div><button type="button" class="calendar-retry-btn" id="calendar-retry-btn">重试</button></div>`);
    }

    function resetCalendarState(view) {
        const now = new Date();
        if (view === 'reservation') {
            calendarState.year = now.getFullYear();
            calendarState.month = now.getMonth();
            calendarState.selectedYmd = null;
            calendarReservations = {};
            return;
        }
        restorationState.year = now.getFullYear();
        restorationState.month = now.getMonth();
        restorationState.selectedYmd = null;
        restorationDays = {};
    }

    function getActiveState() {
        return calendarView === 'reservation' ? calendarState : restorationState;
    }

    async function loadCalendarView(view, options = {}) {
        const { reset = false } = options;
        if (reset) {
            resetCalendarState(view);
        }
        setCalendarHeader(view);
        setCalendarLoading();
        try {
            if (view === 'reservation') {
                await refreshCalendar(calendarState.year, calendarState.month);
            } else {
                await refreshRestorationCalendar(restorationState.year, restorationState.month);
            }
            calendarRetryAction = null;
        } catch (error) {
            console.error('日历加载失败:', error);
            setCalendarError('加载失败，请稍后重试');
            calendarRetryAction = () => loadCalendarView(view);
        }
    }

    async function openCalendarModal() {
        $calendarModal.addClass('visible');
        $('body').css('overflow', 'hidden');
        calendarView = 'reservation';
        setCalendarToggle(calendarView);
        await loadCalendarView(calendarView, { reset: true });
    }

    function closeCalendarModal() {
        $calendarModal.removeClass('visible');
        $('body').css('overflow', '');
    }

    $(document).on('click', '.calendar-toggle-btn', async function() {
        const view = $(this).data('calendar-view');
        if (!view || view === calendarView) {
            return;
        }
        calendarView = view;
        setCalendarToggle(calendarView);
        await loadCalendarView(calendarView, { reset: true });
    });

    async function loadMonthlyReservations(year, month) {
        calendarReservations = {};
        const response = await axios.get(`/Reservation/GetMonthlyCalendar?year=${year}&month=${month + 1}`);
        const list = response.data || [];

        list.forEach(day => {
            const dateObj = new Date(day.date);
            const ymd = formatYmd(dateObj);
            const machines = day.machines || [];
            calendarReservations[ymd] = machines;
        });
    }

    async function refreshCalendar(year, month) {
        await loadMonthlyReservations(year, month);
        renderCalendar(year, month);
    }

    function renderCalendar(year, month) {
        setCalendarTitle(year, month);
        $calendarGrid.empty();

        const todayYmd = formatYmd(new Date());
        const firstDay = new Date(year, month, 1);
        const startDow = firstDay.getDay();
        const daysInMonth = new Date(year, month + 1, 0).getDate();
        const daysInPrevMonth = new Date(year, month, 0).getDate();

        const totalCells = 42;
        const cells = [];

        for (let i = 0; i < totalCells; i++) {
            const isCurrentMonth = i >= startDow && i < startDow + daysInMonth;
            let cellDate;

            if (isCurrentMonth) {
                const dayNumber = i - startDow + 1;
                cellDate = new Date(year, month, dayNumber);
            } else if (i < startDow) {
                const dayNumber = daysInPrevMonth - (startDow - i) + 1;
                cellDate = new Date(year, month - 1, dayNumber);
            } else {
                const dayNumber = i - (startDow + daysInMonth) + 1;
                cellDate = new Date(year, month + 1, dayNumber);
            }

            const ymd = formatYmd(cellDate);
            const classes = ['calendar-day'];
            if (!isCurrentMonth) classes.push('is-outside');
            if (ymd === todayYmd) classes.push('is-today');
            if (calendarState.selectedYmd && ymd === calendarState.selectedYmd) classes.push('is-selected');

            let machinesHtml = '';
            if (isCurrentMonth && calendarReservations[ymd] && calendarReservations[ymd].length > 0) {
                const machines = calendarReservations[ymd];
                machinesHtml = machines.map(m => {
                    const times = (m.timeSlots || []).map(ts => `${ts.userName} ${ts.timeSlot}`).join(' / ');
                    // 存储完整的 timeSlots 数据到 data 属性中（需要序列化）
                    const timeSlotsData = encodeURIComponent(JSON.stringify(m.timeSlots || []));
                    return `
                        <div class="calendar-machine-pill"
                             data-date="${ymd}"
                             data-name="${m.machineName}"
                             data-slots="${timeSlotsData}">
                            ${m.machineName}
                        </div>
                    `;
                }).join('');
                machinesHtml = `<div class="calendar-day-machines">${machinesHtml}</div>`;
            }

            const dayHtml = `
                <div class="${classes.join(' ')}" data-ymd="${ymd}">
                    <div class="calendar-day-number">${cellDate.getDate()}</div>
                    ${machinesHtml}
                </div>
            `;
            cells.push(dayHtml);
        }

        $calendarGrid.append(cells.join(''));
    }

    async function loadRestorationDays(year, month) {
        restorationDays = {};
        const response = await axios.get(`/Restoration/GetMonthlyDays?year=${year}&month=${month + 1}`);
        const list = response.data || [];
        list.forEach(d => {
            const dateObj = new Date(d);
            const ymd = formatYmd(dateObj);
            restorationDays[ymd] = true;
        });
    }

    async function refreshRestorationCalendar(year, month) {
        await loadRestorationDays(year, month);
        renderRestorationCalendar(year, month);
    }

    function renderRestorationCalendar(year, month) {
        setCalendarTitle(year, month);
        $calendarGrid.empty();

        const todayYmd = formatYmd(new Date());
        const firstDay = new Date(year, month, 1);
        const startDow = firstDay.getDay();
        const daysInMonth = new Date(year, month + 1, 0).getDate();
        const daysInPrevMonth = new Date(year, month, 0).getDate();

        const totalCells = 42;
        const cells = [];

        for (let i = 0; i < totalCells; i++) {
            const isCurrentMonth = i >= startDow && i < startDow + daysInMonth;
            let cellDate;

            if (isCurrentMonth) {
                const dayNumber = i - startDow + 1;
                cellDate = new Date(year, month, dayNumber);
            } else if (i < startDow) {
                const dayNumber = daysInPrevMonth - (startDow - i) + 1;
                cellDate = new Date(year, month - 1, dayNumber);
            } else {
                const dayNumber = i - (startDow + daysInMonth) + 1;
                cellDate = new Date(year, month + 1, dayNumber);
            }

            const ymd = formatYmd(cellDate);
            const classes = ['calendar-day'];
            if (!isCurrentMonth) classes.push('is-outside');
            if (ymd === todayYmd) classes.push('is-today');
            if (restorationState.selectedYmd && ymd === restorationState.selectedYmd) classes.push('is-selected');
            const hasRestoration = isCurrentMonth && restorationDays[ymd];
            const badgeHtml = hasRestoration
                ? '<div class="calendar-day-machines"><div class="calendar-machine-pill restoration-pill" data-date="' + ymd + '">已复原</div></div>'
                : '';
            const dayHtml = `
                <div class="${classes.join(' ')}" data-ymd="${ymd}">
                    <div class="calendar-day-number">${cellDate.getDate()}</div>
                    ${badgeHtml}
                </div>
            `;
            cells.push(dayHtml);
        }

        $calendarGrid.append(cells.join(''));
    }

    $('.header-actions .btn-primary').on('click', function() {
        openCalendarModal();
    });

    $('#calendar-back-btn').on('click', function(e) {
        e.preventDefault();
        closeCalendarModal();
    });

    $calendarModal.on('click', function(event) {
        if ($(event.target).is($calendarModal)) {
            closeCalendarModal();
        }
    });

    $('#calendar-prev-btn').on('click', async function() {
        const state = getActiveState();
        state.month -= 1;
        if (state.month < 0) {
            state.month = 11;
            state.year -= 1;
        }
        await loadCalendarView(calendarView);
    });

    $('#calendar-next-btn').on('click', async function() {
        const state = getActiveState();
        state.month += 1;
        if (state.month > 11) {
            state.month = 0;
            state.year += 1;
        }
        await loadCalendarView(calendarView);
    });

    $('#calendar-today-btn').on('click', async function() {
        const now = new Date();
        const state = getActiveState();
        state.year = now.getFullYear();
        state.month = now.getMonth();
        state.selectedYmd = formatYmd(now);
        await loadCalendarView(calendarView);
    });

    $(document).on('click', '#calendar-grid .calendar-day', function() {
        const $cell = $(this);
        if ($cell.hasClass('is-outside')) return;
        const state = getActiveState();
        state.selectedYmd = $cell.data('ymd');
        $('#calendar-grid .calendar-day').removeClass('is-selected');
        $cell.addClass('is-selected');
    });

    $(document).on('click', '.calendar-machine-pill', function(event) {
        event.stopPropagation();
        
        // 如果点击的是复原记录的 pill，则不执行此逻辑
        if ($(this).hasClass('restoration-pill')) {
            return;
        }

        const date = $(this).data('date');
        const name = $(this).data('name');
        // 从 data-slots 中获取完整的 timeSlots 数据
        let timeSlots = [];
        const slotsData = $(this).data('slots');
        if (slotsData) {
            try {
                timeSlots = JSON.parse(decodeURIComponent(slotsData));
            } catch (e) {
                console.error("解析预约数据失败", e);
            }
        }

        openCalendarDetailModal(date, name, timeSlots);
    });

    // 打开预约详情模态框
    function openCalendarDetailModal(date, machineName, timeSlots) {
        $calendarDetailModal.addClass('visible');
        $('body').css('overflow', 'hidden');

        $('#detail-date').text(date);
        $('#detail-machine').text(machineName);
        
        const $list = $('#calendar-detail-list');
        $list.empty();

        if (!timeSlots || timeSlots.length === 0) {
            $list.append('<p style="text-align: center; color: #999;">暂无预约记录</p>');
            return;
        }

        timeSlots.forEach(slot => {
            // 判断是否是当前用户的预约
            const isCurrentUser = slot.employeeId === CURRENT_USER_ID;
            
            let btnHtml = '';
            if (isCurrentUser) {
                btnHtml = `<button class="btn-cancel-reservation" data-id="${slot.reservationId}" data-employee="${slot.employeeId}">取消预约</button>`;
            }

            const itemHtml = `
                <div class="calendar-detail-item">
                    <div>
                        <span class="time-info">${slot.timeSlot}</span>
                        <span class="user-info">${slot.userName}</span>
                    </div>
                    ${btnHtml}
                </div>
            `;
            $list.append(itemHtml);
        });
    }

    // 关闭预约详情模态框
    function closeCalendarDetailModal() {
        $calendarDetailModal.removeClass('visible');
        $('body').css('overflow', '');
    }

    $('#calendar-detail-back-btn').on('click', function() {
        closeCalendarDetailModal();
    });

    // 点击背景关闭
    $calendarDetailModal.on('click', function(event) {
        if ($(event.target).is($calendarDetailModal)) {
            closeCalendarDetailModal();
        }
    });

    // 处理取消预约点击
    $(document).on('click', '.btn-cancel-reservation', async function() {
        const reservationId = $(this).data('id');
        const employeeId = $(this).data('employee');

        const confirmed = confirm('确定要取消这条预约吗？此操作不可恢复。');
        if (!confirmed) return;

        try {
            const response = await axios.post('/Reservation/Cancel', {
                reservationId: reservationId,
                employeeId: employeeId
            });

            if (response.status === 200) {
                alert('预约取消成功');
                closeCalendarDetailModal();
                // 刷新日历
                const state = getActiveState();
                await refreshCalendar(state.year, state.month);
            }
        } catch (error) {
            console.error("取消预约失败:", error);
            let msg = '取消失败';
            if (error.response && error.response.data) {
                msg += ': ' + (typeof error.response.data === 'string' ? error.response.data : JSON.stringify(error.response.data));
            }
            alert(msg);
        }
    });

    $(document).on('click', '#calendar-retry-btn', function() {
        if (calendarRetryAction) {
            calendarRetryAction();
        }
    });

    const $restorationModal = $('#restoration-modal');

    async function openRestorationModal() {
        $restorationModal.addClass('visible');
        $('body').css('overflow', 'hidden');
        
        // 初始化标签页：默认显示第一个“复原记录”
        $restorationModal.find('.tab-btn').removeClass('active');
        $restorationModal.find('.tab-btn[data-tab="restoration-add-tab"]').addClass('active');
        $restorationModal.find('.tab-pane').removeClass('active');
        $restorationModal.find('#restoration-add-tab').addClass('active');

        // 重置所有表单
        $('#restoration-form')[0].reset();
        $('#damage-form')[0].reset();
        $('#borrow-form')[0].reset();
        
        // 加载机器数据到各个表单
        await loadRestorationMachines(); // 加载复原记录的复选框列表
        await loadMachinesToSelect('#damage-machine-id'); // 加载损坏记录的选择框
        await loadMachinesToSelect('#borrow-machine-id'); // 加载拆借记录的选择框
    }

    function closeRestorationModal() {
        $restorationModal.removeClass('visible');
        $('body').css('overflow', '');
    }

    // 将机器列表加载到 select 元素中
    async function loadMachinesToSelect(selectId) {
        const $select = $(selectId);
        if ($select.length === 0) return;
        
        try {
            const response = await axios.get('/Machine/GetAllMachines');
            const machines = response.data || [];
            $select.find('option:not(:first)').remove(); // 保留“请选择设备”选项
            
            machines.forEach(machine => {
                $select.append(`<option value="${machine.id}">${machine.name}</option>`);
            });
        } catch (error) {
            console.error('加载设备列表失败:', error);
        }
    }

    async function loadRestorationMachines() {
        try {
            const response = await axios.get('/Machine/GetAllMachines');
            const machines = response.data || [];
            const $list = $('#restoration-machine-list');
            $list.empty();

            if (!machines || machines.length === 0) {
                $list.append('<p style="text-align: center; padding: 10px;">数据库中暂无设备数据</p>');
                return;
            }

            machines.forEach(machine => {
                const item = `
                    <label>
                        <input type="checkbox" value="${machine.id}" data-name="${machine.name}">
                        ${machine.name}
                    </label>
                `;
                $list.append(item);
            });
        } catch (error) {
            console.error('加载复原设备列表失败:', error);
        }
    }

    $('.header-actions .btn-purple').on('click', function() {
        openRestorationModal();
    });

    $('#restoration-back-btn').on('click', function(e) {
        e.preventDefault();
        closeRestorationModal();
    });

    // 部品损坏记录表单提交
    $('#damage-form').on('submit', async function(e) {
        e.preventDefault();

        const $btn = $(this).find('button[type="submit"]');
        const originalText = $btn.text();
        $btn.prop('disabled', true).text('提交中...');

        const data = {
            employeeId: 1, // 默认为1或根据需要设置
            machineId: parseInt($('#damage-machine-id').val(), 10),
            partName: $('#damage-part-name').val(),
            partNumber: $('#damage-part-no').val(),
            damageDescription: $('#damage-desc').val(),
            damageDate: new Date().toISOString(), // 设置当前日期
            reporter: $('#damage-reporter').val()
        };

        console.log('正在提交损坏记录:', data);

        try {
            const response = await axios.post('/PartDamage/CreatePartDamage', data);
            
            if (response.status === 200) {
                alert('部品损坏记录提交成功！');
                $('#damage-form')[0].reset();
                closeRestorationModal();
            } else {
                alert('提交失败，服务器返回了错误。');
            }
        } catch (error) {
            console.error('提交损坏记录失败:', error);
            let msg = '提交失败';
            if (error.response) {
                if (typeof error.response.data === 'string') {
                    msg = error.response.data;
                } else if (error.response.data && error.response.data.errors) {
                    const errors = error.response.data.errors;
                    msg = Object.keys(errors).map(key => `${key}: ${errors[key].join(', ')}`).join('\n');
                } else {
                    msg = error.response.statusText || '服务器内部错误';
                }
            } else {
                msg = error.message || '网络请求失败，请检查后端服务是否运行';
            }
            alert('提交损坏记录失败：\n' + msg);
        } finally {
            $btn.prop('disabled', false).text(originalText);
        }
    });

    // 部品拆借记录表单提交
    $('#borrow-form').on('submit', async function(e) {
        e.preventDefault();

        const $btn = $(this).find('button[type="submit"]');
        const originalText = $btn.text();
        $btn.prop('disabled', true).text('提交中...');

        // 预计归还日期，如果没有填写则设为 null 或当前日期（根据后端要求）
        const returnDateVal = $('#borrow-return-date').val();
        
        const data = {
            employeeId: 1, // 默认为1或根据需要设置
            machineId: parseInt($('#borrow-machine-id').val(), 10),
            partName: $('#borrow-part-name').val(),
            partNumber: $('#borrow-part-no').val(),
            reason: $('#borrow-reason').val(),
            borrower: $('#borrow-user').val(),
            expectedReturnDate: returnDateVal ? new Date(returnDateVal).toISOString() : new Date().toISOString()
        };

        console.log('正在提交拆借记录:', data);

        try {
            const response = await axios.post('/PartBorrow/CreatePartBorrow', data);
            
            if (response.status === 200) {
                alert('部品拆借记录提交成功！');
                $('#borrow-form')[0].reset();
                closeRestorationModal();
            } else {
                alert('提交失败，服务器返回了错误。');
            }
        } catch (error) {
            console.error('提交拆借记录失败:', error);
            let msg = '提交失败';
            if (error.response) {
                if (typeof error.response.data === 'string') {
                    msg = error.response.data;
                } else if (error.response.data && error.response.data.errors) {
                    const errors = error.response.data.errors;
                    msg = Object.keys(errors).map(key => `${key}: ${errors[key].join(', ')}`).join('\n');
                } else {
                    msg = error.response.statusText || '服务器内部错误';
                }
            } else {
                msg = error.message || '网络请求失败，请检查后端服务是否运行';
            }
            alert('提交拆借记录失败：\n' + msg);
        } finally {
            $btn.prop('disabled', false).text(originalText);
        }
    });

    $('.damage-cancel-btn, .borrow-cancel-btn').on('click', function() {
        closeRestorationModal();
    });

    $restorationModal.on('click', function(event) {
        if ($(event.target).is($restorationModal)) {
            closeRestorationModal();
        }
    });

    $('#restoration-reset-btn').on('click', function() {
        const form = $('#restoration-form')[0];
        if (form) {
            form.reset();
        }
        $('#restoration-machine-list input[type="checkbox"]').prop('checked', false);
    });

    $('#restoration-form').on('submit', async function(e) {
        e.preventDefault();

        const $btn = $(this).find('button[type="submit"]');
        const originalText = $btn.text();
        $btn.prop('disabled', true).text('提交中...');

        const date = $('#restoration-date').val();
        const userName = $('#restoration-user-name').val();
        const machines = $('#restoration-machine-list input[type="checkbox"]:checked').map(function() {
            return {
                id: $(this).val(),
                name: $(this).data('name') || ''
            };
        }).get();

        if (!date || !userName) {
            alert('请填写复原日期和使用人姓名');
            $btn.prop('disabled', false).text(originalText);
            return;
        }

        if (!machines || machines.length === 0) {
            alert('请至少选择一个使用的设备');
            $btn.prop('disabled', false).text(originalText);
            return;
        }

        const requiredRadioNames = [
            'restoration-software',
            'restoration-nozzle',
            'restoration-network',
            'restoration-home',
            'restoration-voltage',
            'restoration-tool',
            'restoration-document'
        ];

        for (let i = 0; i < requiredRadioNames.length; i++) {
            const name = requiredRadioNames[i];
            if (!$(`input[name="${name}"]:checked`).length) {
                alert('请完成所有带*号的复原确认项');
                $btn.prop('disabled', false).text(originalText);
                return;
            }
        }

        const checks = {
            software: $('input[name="restoration-software"]:checked').val() === 'true',
            nozzle: $('input[name="restoration-nozzle"]:checked').val() === 'true',
            network: $('input[name="restoration-network"]:checked').val() === 'true',
            home: $('input[name="restoration-home"]:checked').val() === 'true',
            voltage: $('input[name="restoration-voltage"]:checked').val() === 'true',
            tool: $('input[name="restoration-tool"]:checked').val() === 'true',
            document: $('input[name="restoration-document"]:checked').val() === 'true'
        };

        const payload = {
            userName,
            restorationDate: date,
            softwareSystemRetrun: checks.software,
            nozzleRetrun: checks.nozzle,
            networkCableRetrun: checks.network,
            homeAppliancesRetrun: checks.home,
            voltageStabilizerRetrun: checks.voltage,
            toolRetrun: checks.tool,
            documentFilling: checks.document,
            problemsFound: $('#restoration-problems').val(),
            notes: $('#restoration-notes').val(),
            machineId: machines.map(m => parseInt(m.id, 10)),
            employeeId: 0
        };

        try {
            await axios.post('/Restoration/Create', payload);
            alert('复原记录提交成功');
            const form = $('#restoration-form')[0];
            if (form) {
                form.reset();
            }
            $('#restoration-machine-list input[type="checkbox"]').prop('checked', false);
            const d = new Date(date);
            restorationState.year = d.getFullYear();
            restorationState.month = d.getMonth();
            restorationState.selectedYmd = formatYmd(d);
            await refreshRestorationCalendar(restorationState.year, restorationState.month);
        } catch (error) {
            console.error('提交复原记录失败:', error);
            let msg = '提交失败';
            if (error.response) {
                // 后端返回了错误响应
                if (typeof error.response.data === 'string') {
                    msg = error.response.data;
                } else if (error.response.data && error.response.data.title) {
                    msg = error.response.data.title;
                } else if (error.response.data && error.response.data.errors) {
                    // 处理 ASP.NET Core 验证错误
                    const errors = error.response.data.errors;
                    msg = Object.keys(errors).map(key => `${key}: ${errors[key].join(', ')}`).join('\n');
                } else {
                    msg = JSON.stringify(error.response.data);
                }
            } else {
                msg = error.message || '网络请求失败，请检查后端服务是否运行';
            }
            alert('提交复原记录失败：\n' + msg);
        } finally {
            $btn.prop('disabled', false).text(originalText);
        }
    });

    $(document).on('click', '.restoration-pill', async function(event) {
        event.stopPropagation();
        const date = $(this).data('date');
        try {
            const response = await axios.get(`/Restoration/GetByDate?date=${encodeURIComponent(date)}`);
            const list = response.data || [];
            if (!list.length) {
                alert(`${date} 暂无复原记录`);
                return;
            }

            const messages = list.map((item, index) => {
                const machines = (item.machines || []).map(m => m.name).join('、');
                const check = (val) => val ? '√ 是' : '× 否';
                
                let msg = `记录 ${index + 1}：\n`;
                msg += `使用人：${item.userName || '未知'}\n`;
                msg += `使用设备：${machines || '无'}\n`;
                msg += `--------------------------\n`;
                msg += `[复原确认项]\n`;
                msg += `1. 软件系统设定回复：${check(item.softwareSystemRetrun)}\n`;
                msg += `2. 吸嘴归位：${check(item.nozzleRetrun)}\n`;
                msg += `3. 网线异动回复：${check(item.networkCableRetrun)}\n`;
                msg += `4. 电脑/空压机/空调归位：${check(item.homeAppliancesRetrun)}\n`;
                msg += `5. 稳压器/门窗灯：${check(item.voltageStabilizerRetrun)}\n`;
                msg += `6. 工具归位整理：${check(item.toolRetrun)}\n`;
                msg += `7. 使用文档填写：${check(item.documentFilling)}\n`;
                msg += `--------------------------\n`;
                msg += `发现问题：${item.problemsFound || '无'}\n`;
                msg += `其他备注：${item.notes || '无'}\n`;
                return msg;
            });

            alert(`${date} 复原详细记录：\n\n${messages.join('\n\n==========================\n\n')}`);
        } catch (error) {
            console.error('获取指定日期复原记录失败:', error);
            alert('获取复原记录失败，请稍后重试');
        }
    });
});
