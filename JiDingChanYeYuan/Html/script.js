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

    // 点击机台管理按钮
    $('.btn-orange').on('click', function() {
        openMgmtModal();
    });

    function openMgmtModal() {
        $mgmtModal.addClass('visible');
        $('body').css('overflow', 'hidden');
        // 默认显示第一个选项卡
        switchTab('status-tab');
        loadAllMachines();
    }

    function closeMgmtModal() {
        $mgmtModal.removeClass('visible');
        $('body').css('overflow', '');
        $('#add-machine-form')[0].reset();
        // 关闭时确保首页数据是最新的
        loadHomeMachines();
    }

    $('.mgmt-back-btn, .mgmt-cancel-btn').on('click', function() {
        closeMgmtModal();
    });

    // 选项卡切换逻辑
    $('.tab-btn').on('click', function() {
        const tabId = $(this).data('tab');
        switchTab(tabId);
    });

    function switchTab(tabId) {
        $('.tab-btn').removeClass('active');
        $(`.tab-btn[data-tab="${tabId}"]`).addClass('active');
        $('.tab-pane').removeClass('active');
        $(`#${tabId}`).addClass('active');

        if (tabId === 'status-tab') {
            loadAllMachines();
        }
    }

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
            $list.append(`<p style="color: #ff4d4d; text-align: center; padding: 20px;">加载失败: ${error.message}</p>`);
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
            loadHomeMachines(); // 实时刷新首页机器列表
            switchTab('status-tab'); // 返回列表页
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
        
        const startTime = $('#modal-start-time').val();
        const endTime = $('#modal-end-time').val();

        if (startTime >= endTime) {
            alert('结束时间必须晚于开始时间');
            return;
        }

        // 构造符合 CreateReservation DTO 的数据对象
        const reservationData = {
            machineId: $('#modal-machine-name').data('id'),
            employeeId: 1,
            customerName: $('#modal-customer-name').val(),
            reservationDate: $('#modal-date').val(),
            timeSlot: `${startTime}-${endTime}`, // 组合成 HH:mm-HH:mm 格式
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
                const confirmed = confirm(`当前机器预约时间段冲突：\n${conflicts.join('\n')}\n是否要继续预约？`);
                if (!confirmed) {
                    console.log("用户取消了冲突的预约");
                    return;
                }
            }

            // 2. 提交预约
            // 如果你是通过 http://localhost:端口/index.html 访问的，可以直接用相对路径
            // 已经在顶部设置了 axios.defaults.baseURL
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
});
