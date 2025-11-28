-- Filename: 002_seed_workflows.sql
-- Description: Seeds the Workflows table with the initial Order Processing workflow and decision table.

-- Note: The XML content has single quotes escaped by doubling them ('').

-- Seed the BPMN Process Definition
-- This process will be triggered by a "OrderCreatedEvent" (or similar).
IF NOT EXISTS (SELECT 1 FROM Workflows WHERE Name = 'Order Processing BPMN')
BEGIN
    INSERT INTO Workflows (Id, Name, BpmnDefinition, DeployedVersion, IsActive, CreatedAt, UpdatedAt, TenantId, TriggerEvent)
    VALUES (
        NEWID(),
        'Order Processing BPMN',
        '<?xml version="1.0" encoding="UTF-8"?>
<bpmn:definitions xmlns:bpmn="http://www.omg.org/spec/BPMN/20100524/MODEL" xmlns:bpmndi="http://www.omg.org/spec/BPMN/20100524/DI" xmlns:dc="http://www.omg.org/spec/DD/20100524/DC" xmlns:zeebe="http://camunda.org/schema/zeebe/1.0" xmlns:di="http://www.omg.org/spec/DD/20100524/DI" xmlns:modeler="http://camunda.org/schema/modeler/1.0" id="Definitions_1" targetNamespace="http://bpmn.io/schema/bpmn" exporter="Camunda Modeler" exporterVersion="5.0.0" modeler:executionPlatform="Camunda Cloud" modeler:executionPlatformVersion="8.0.0">
  <bpmn:process id="Process_OrderProcessing" name="Order Processing" isExecutable="true">
    <bpmn:startEvent id="StartEvent_OrderReceived" name="Order Received">
      <bpmn:outgoing>Flow_1</bpmn:outgoing>
    </bpmn:startEvent>
    <bpmn:sequenceFlow id="Flow_1" sourceRef="StartEvent_OrderReceived" targetRef="Task_EvaluateApproval" />
    <bpmn:businessRuleTask id="Task_EvaluateApproval" name="Evaluate Order Approval">
      <bpmn:extensionElements>
        <zeebe:decision id="Decision_OrderApproval" decisionId="Decision_OrderApprovalRules" resultVariable="approvalResult" />
      </bpmn:extensionElements>
      <bpmn:incoming>Flow_1</bpmn:incoming>
      <bpmn:outgoing>Flow_2</bpmn:outgoing>
    </bpmn:businessRuleTask>
    <bpmn:sequenceFlow id="Flow_2" sourceRef="Task_EvaluateApproval" targetRef="Gateway_Approval" />
    <bpmn:exclusiveGateway id="Gateway_Approval" name="Approved?">
      <bpmn:incoming>Flow_2</bpmn:incoming>
      <bpmn:outgoing>Flow_AutoApproved</bpmn:outgoing>
      <bpmn:outgoing>Flow_ManualReview</bpmn:outgoing>
    </bpmn:exclusiveGateway>
    <bpmn:sequenceFlow id="Flow_AutoApproved" name="Yes" sourceRef="Gateway_Approval" targetRef="Task_AutoApprove">
      <bpmn:conditionExpression xsi:type="bpmn:tFormalExpression" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">= approvalResult = "auto-approve"</bpmn:conditionExpression>
    </bpmn:sequenceFlow>
    <bpmn:serviceTask id="Task_AutoApprove" name="Auto-Approve Order">
      <bpmn:extensionElements>
        <zeebe:taskDefinition type="auto-approve-order" />
      </bpmn:extensionElements>
      <bpmn:incoming>Flow_AutoApproved</bpmn:incoming>
      <bpmn:outgoing>Flow_End1</bpmn:outgoing>
    </bpmn:serviceTask>
    <bpmn:endEvent id="EndEvent_Approved" name="Order Approved">
      <bpmn:incoming>Flow_End1</bpmn:incoming>
    </bpmn:endEvent>
    <bpmn:sequenceFlow id="Flow_End1" sourceRef="Task_AutoApprove" targetRef="EndEvent_Approved" />
    <bpmn:sequenceFlow id="Flow_ManualReview" name="No" sourceRef="Gateway_Approval" targetRef="Task_ManualReview">
       <bpmn:conditionExpression xsi:type="bpmn:tFormalExpression" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">= approvalResult = "manual-review"</bpmn:conditionExpression>
    </bpmn:sequenceFlow>
    <bpmn:userTask id="Task_ManualReview" name="Review Order Manually">
      <bpmn:incoming>Flow_ManualReview</bpmn:incoming>
      <bpmn:outgoing>Flow_End2</bpmn:outgoing>
    </bpmn:userTask>
    <bpmn:endEvent id="EndEvent_Reviewed" name="Order Sent for Review">
      <bpmn:incoming>Flow_End2</bpmn:incoming>
    </bpmn:endEvent>
    <bpmn:sequenceFlow id="Flow_End2" sourceRef="Task_ManualReview" targetRef="EndEvent_Reviewed" />
  </bpmn:process>
</bpmn:definitions>',
        1,
        1,
        GETUTCDATE(),
        GETUTCDATE(),
        '00000000-0000-0000-0000-000000000000', -- System-level workflow, no specific tenant
        'OrderCreatedEvent'
    );
END

-- Seed the DMN Decision Table
-- This DMN is associated with the BPMN process above.
IF NOT EXISTS (SELECT 1 FROM Workflows WHERE Name = 'Order Approval DMN')
BEGIN
    INSERT INTO Workflows (Id, Name, BpmnDefinition, DeployedVersion, IsActive, CreatedAt, UpdatedAt, TenantId, TriggerEvent)
    VALUES (
        NEWID(),
        'Order Approval DMN',
        '<?xml version="1.0" encoding="UTF-8"?>
<definitions xmlns="https://www.omg.org/spec/DMN/20191111/MODEL/" id="Definitions_1" name="Order Approval Rules" namespace="http://camunda.org/schema/1.0/dmn" exporter="Camunda Modeler" exporterVersion="5.0.0">
  <decision id="Decision_OrderApprovalRules" name="Order Approval Rules">
    <decisionTable id="DecisionTable_1" hitPolicy="FIRST">
      <input id="Input_OrderTotal" label="Order Total">
        <inputExpression id="InputExpression_1" typeRef="double">
          <text>orderTotal</text>
        </inputExpression>
      </input>
      <input id="Input_CustomerTier" label="Customer Tier">
        <inputExpression id="InputExpression_2" typeRef="string">
          <text>customerTier</text>
        </inputExpression>
      </input>
      <output id="Output_ApprovalResult" name="Approval Result" typeRef="string" />
      <rule id="Rule_1">
        <inputEntry id="UnaryTests_1">
          <text>&lt; 100</text>
        </inputEntry>
        <inputEntry id="UnaryTests_2">
          <text></text>
        </inputEntry>
        <outputEntry id="LiteralExpression_1">
          <text>"auto-approve"</text>
        </outputEntry>
      </rule>
      <rule id="Rule_2">
        <inputEntry id="UnaryTests_3">
          <text>&gt;= 100</text>
        </inputEntry>
        <inputEntry id="UnaryTests_4">
          <text>"gold"</text>
        </inputEntry>
        <outputEntry id="LiteralExpression_2">
          <text>"auto-approve"</text>
        </outputEntry>
      </rule>
      <rule id="Rule_3">
        <inputEntry id="UnaryTests_5">
          <text>&gt;= 100</text>
        </inputEntry>
        <inputEntry id="UnaryTests_6">
          <text>"silver"</text>
        </inputEntry>
        <outputEntry id="LiteralExpression_3">
          <text>"manual-review"</text>
        </outputEntry>
      </rule>
    </decisionTable>
  </decision>
</definitions>',
        1,
        1,
        GETUTCDATE(),
        GETUTCDATE(),
        '00000000-0000-0000-0000-000000000000', -- System-level
        NULL -- DMNs are not triggered directly by events
    );
END
GO
