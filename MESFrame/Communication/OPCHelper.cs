using System;
using System.Threading.Tasks;
using Opc.Ua;
using Opc.Ua.Client;

namespace MESFrame.Communication
{
    /// <summary>
    /// OPC UA通信辅助类
    /// </summary>
    public class OPCHelper : IDisposable
    {
        private Session? _session;
        private bool _isConnected = false;

        public bool IsConnected => _isConnected && _session != null && _session.Connected;

        /// <summary>连接到OPC UA服务器</summary>
        public async Task<bool> ConnectAsync(string serverUrl, string? username = null, string? password = null)
        {
            try
            {
                var config = new ApplicationConfiguration
                {
                    ApplicationName = "MESFrame",
                    ApplicationUri = Utils.Format(@"urn:{0}:MESFrame", System.Net.Dns.GetHostName()),
                    ApplicationType = ApplicationType.Client,
                    SecurityConfiguration = new SecurityConfiguration
                    {
                        ApplicationCertificate = new CertificateIdentifier { StoreType = "Directory", StorePath = "OPC Foundation/CertificateStores/MachineDefault" },
                        TrustedIssuerCertificates = new CertificateTrustList { StoreType = "Directory", StorePath = "OPC Foundation/CertificateStores/UA Certificate Authorities" },
                        TrustedPeerCertificates = new CertificateTrustList { StoreType = "Directory", StorePath = "OPC Foundation/CertificateStores/UA Applications" },
                        RejectedCertificateStore = new CertificateTrustList { StoreType = "Directory", StorePath = "OPC Foundation/CertificateStores/RejectedCertificates" },
                        AutoAcceptUntrustedCertificates = true
                    },
                    TransportConfigurations = new TransportConfigurationCollection(),
                    TransportQuotas = new TransportQuotas { OperationTimeout = 60000 },
                    ClientConfiguration = new ClientConfiguration { DefaultSessionTimeout = 60000 }
                };

                await config.Validate(ApplicationType.Client);

                // 使用 ApplicationConfiguration 参数的重载以支持 ECC
                var endpointDescription = CoreClientUtils.SelectEndpoint(config, serverUrl, false);
                var endpointConfiguration = EndpointConfiguration.Create(config);
                var configuredEndpoint = new ConfiguredEndpoint(null, endpointDescription, endpointConfiguration);

                UserIdentity? identity = null;
                if (!string.IsNullOrEmpty(username))
                {
                    identity = new UserIdentity(username, password ?? "");
                }

                _session = await Session.Create(
                    config,
                    configuredEndpoint,
                    false,
                    "MESFrame",
                    60000,
                    identity,
                    null);

                _isConnected = _session.Connected;
                return _isConnected;
            }
            catch (Exception ex)
            {
                throw new Exception($"OPC UA连接失败: {ex.Message}");
            }
        }

        /// <summary>读取节点值</summary>
        public object? ReadNodeValue(string nodeId)
        {
            if (!IsConnected || _session == null)
                throw new Exception("OPC UA未连接");

            try
            {
                var node = _session.ReadValue(nodeId);
                return node?.Value;
            }
            catch (Exception ex)
            {
                throw new Exception($"读取节点失败: {ex.Message}");
            }
        }

        private static uint _requestHandleCounter = 0;

        /// <summary>写入节点值</summary>
        public void WriteNodeValue(string nodeId, object value)
        {
            if (!IsConnected || _session == null)
                throw new Exception("OPC UA未连接");

            try
            {
                var writeValue = new WriteValue
                {
                    NodeId = nodeId,
                    AttributeId = Attributes.Value,
                    Value = new DataValue { Value = value }
                };
                var writeValues = new WriteValueCollection { writeValue };
                
                // Write 方法需要 RequestHeader 参数
                // RequestHandle 是客户端定义的唯一标识符，用于匹配请求和响应
                var requestHeader = new RequestHeader
                {
                    Timestamp = DateTime.UtcNow,
                    RequestHandle = ++_requestHandleCounter  // 使用递增计数器生成唯一句柄
                };
                
                _session.Write(requestHeader, writeValues, out var results, out var diagnosticInfos);
                
                // 检查结果
                if (results != null && results.Count > 0 && StatusCode.IsBad(results[0]))
                {
                    throw new Exception($"写入失败: {results[0]}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"写入节点失败: {ex.Message}");
            }
        }

        /// <summary>订阅节点变化</summary>
        public void SubscribeNode(string nodeId, MonitoredItemNotificationEventHandler callback)
        {
            if (!IsConnected || _session == null)
                throw new Exception("OPC UA未连接");

            try
            {
                var subscription = new Subscription(_session.DefaultSubscription) { PublishingInterval = 1000 };
                var item = new MonitoredItem(subscription.DefaultItem)
                {
                    DisplayName = nodeId,
                    StartNodeId = nodeId
                };
                item.Notification += callback;
                subscription.AddItem(item);
                subscription.Create();
                _session.AddSubscription(subscription);
            }
            catch (Exception ex)
            {
                throw new Exception($"订阅节点失败: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            _session?.Close();
            _session?.Dispose();
            _isConnected = false;
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
