
-- =============================================
-- DEALS
-- =============================================

INSERT INTO deals
(title, customer, description, estimated_deadline, status, created_at)
VALUES
('Chatbot for customerservice', 'Nvidea',
 'A chatbot that can help customers navigate the Nvidea environment and help with customer support.',
 '2027-03-31', 2, '2026-11-24 11:15:24'),

('AI product quality scanner', 'PotatoFactory',
 'An AI system that can detect whether potatoes are unsuitable for sale and clear them from the conveyor belt.',
 '2027-06-30', 3, '2026-10-10 12:15:24');


-- =============================================
-- MODULES
-- =============================================

INSERT INTO modules (name, complexity) VALUES
('Authentication', 1),
('UserManagement', 1),
('Dashboard', 1),
('NotificationCenter', 1),
('Logging', 1),
('EmailService', 1),
('FileUpload', 1),
('PaymentGateway', 2),
('Reporting', 2),
('RoleManagement', 2),
('SearchEngine', 2),
('Analytics', 2),
('CMS', 2),
('APIIntegration', 2),
('ERPIntegration', 3),
('LegacySystemMigration', 3),
('AIRecommendationEngine', 3),
('MultiTenantArchitecture', 3),
('CustomWorkflowEngine', 3),
('RealTimeDataSync', 3);


-- =============================================
-- REQUIREMENTS
-- =============================================

INSERT INTO requirements
(deal_id, title, description, type, priority, deadline)
VALUES

((SELECT id FROM deals WHERE title = 'Chatbot for customerservice'),
 'Chat interface',
 'Create a chat interface where customers can communicate with the AI chatbot.',
 1, 3, '2027-01-15'),

((SELECT id FROM deals WHERE title = 'Chatbot for customerservice'),
 'User authentication',
 'Customers must be able to authenticate themselves before accessing personalized support features.',
 1, 2, '2027-01-20'),

((SELECT id FROM deals WHERE title = 'Chatbot for customerservice'),
 'Knowledge base integration',
 'The chatbot must be able to retrieve information from the Nvidia knowledge base and documentation.',
 1, 3, '2027-02-01'),

((SELECT id FROM deals WHERE title = 'Chatbot for customerservice'),
 'AI response generation',
 'The chatbot must generate relevant answers based on the customers questions and available knowledge.',
 1, 3, '2027-02-10'),

((SELECT id FROM deals WHERE title = 'Chatbot for customerservice'),
 'Conversation history',
 'Customers must be able to review their previous conversations with the chatbot.',
 1, 2, '2027-02-15'),

((SELECT id FROM deals WHERE title = 'Chatbot for customerservice'),
 'Human support escalation',
 'Customers must be able to request assistance from a human support employee when the chatbot cannot solve their problem.',
 1, 3, '2027-02-20'),

((SELECT id FROM deals WHERE title = 'Chatbot for customerservice'),
 'Response time',
 'The chatbot should respond to user messages within a reasonable amount of time.',
 3, 2, '2027-02-25'),

((SELECT id FROM deals WHERE title = 'Chatbot for customerservice'),
 'Data privacy',
 'Customer conversations and personal information must be stored and processed securely.',
 3, 3, '2027-03-01'),

((SELECT id FROM deals WHERE title = 'AI product quality scanner'),
 'Camera integration',
 'Integrate industrial cameras into the conveyor belt system to capture images of potatoes.',
 2, 3, '2027-01-15'),

((SELECT id FROM deals WHERE title = 'AI product quality scanner'),
 'Image processing',
 'Process captured images and prepare them for AI-based quality analysis.',
 2, 3, '2027-02-01'),

((SELECT id FROM deals WHERE title = 'AI product quality scanner'),
 'AI quality detection',
 'The AI must detect potatoes that are unsuitable for sale based on visual characteristics.',
 1, 3, '2027-02-15'),

((SELECT id FROM deals WHERE title = 'AI product quality scanner'),
 'Defect classification',
 'The system must classify defects such as discoloration, rot, damage and abnormal shapes.',
 1, 3, '2027-02-20'),

((SELECT id FROM deals WHERE title = 'AI product quality scanner'),
 'Conveyor belt integration',
 'Integrate the detection system with the conveyor belt so rejected potatoes can be removed automatically.',
 2, 3, '2027-03-01'),

((SELECT id FROM deals WHERE title = 'AI product quality scanner'),
 'Detection dashboard',
 'Provide a dashboard showing scanned potatoes, rejected products and overall quality statistics.',
 1, 2, '2027-03-15'),

((SELECT id FROM deals WHERE title = 'AI product quality scanner'),
 'Processing performance',
 'The system must process images fast enough to keep up with the speed of the conveyor belt.',
 3, 3, '2027-03-20'),

((SELECT id FROM deals WHERE title = 'AI product quality scanner'),
 'Accuracy monitoring',
 'The system must provide insight into false positives and false negatives to monitor detection accuracy.',
 1, 2, '2027-04-01');


-- =============================================
-- MODULES REQUIREMENTS
-- =============================================

INSERT INTO modules_requirements (module_id, requirement_id)
VALUES

((SELECT id FROM modules WHERE name = 'Dashboard'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Chat interface' AND d.title = 'Chatbot for customerservice')),

((SELECT id FROM modules WHERE name = 'Authentication'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'User authentication' AND d.title = 'Chatbot for customerservice')),

((SELECT id FROM modules WHERE name = 'APIIntegration'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Knowledge base integration' AND d.title = 'Chatbot for customerservice')),

((SELECT id FROM modules WHERE name = 'AIRecommendationEngine'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'AI response generation' AND d.title = 'Chatbot for customerservice')),

((SELECT id FROM modules WHERE name = 'Reporting'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Conversation history' AND d.title = 'Chatbot for customerservice')),

((SELECT id FROM modules WHERE name = 'NotificationCenter'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Human support escalation' AND d.title = 'Chatbot for customerservice')),

((SELECT id FROM modules WHERE name = 'MultiTenantArchitecture'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Response time' AND d.title = 'Chatbot for customerservice')),

((SELECT id FROM modules WHERE name = 'Authentication'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Data privacy' AND d.title = 'Chatbot for customerservice')),

((SELECT id FROM modules WHERE name = 'APIIntegration'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Camera integration' AND d.title = 'AI product quality scanner')),

((SELECT id FROM modules WHERE name = 'AIRecommendationEngine'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Image processing' AND d.title = 'AI product quality scanner')),

((SELECT id FROM modules WHERE name = 'AIRecommendationEngine'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'AI quality detection' AND d.title = 'AI product quality scanner')),

((SELECT id FROM modules WHERE name = 'AIRecommendationEngine'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Defect classification' AND d.title = 'AI product quality scanner')),

((SELECT id FROM modules WHERE name = 'RealTimeDataSync'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Conveyor belt integration' AND d.title = 'AI product quality scanner')),

((SELECT id FROM modules WHERE name = 'Dashboard'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Detection dashboard' AND d.title = 'AI product quality scanner')),

((SELECT id FROM modules WHERE name = 'RealTimeDataSync'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Processing performance' AND d.title = 'AI product quality scanner')),

((SELECT id FROM modules WHERE name = 'Reporting'),
 (SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Accuracy monitoring' AND d.title = 'AI product quality scanner'));


-- =============================================
-- MESSAGES
-- =============================================

INSERT INTO messages
(requirement_id, author, text, send_at, requested_deadline, deadline_adapted)
VALUES

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Chat interface' AND d.title = 'Chatbot for customerservice'),
 'ProjectManager',
 'The initial chat interface design has been approved. We can start development.',
 '2026-11-25 09:30:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'User authentication' AND d.title = 'Chatbot for customerservice'),
 'Developer',
 'Authentication will be implemented using the existing authentication module.',
 '2026-11-25 10:15:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Knowledge base integration' AND d.title = 'Chatbot for customerservice'),
 'AI Engineer',
 'We need access to the knowledge base API before we can finish this integration.',
 '2026-11-26 14:00:00+01', '2027-02-05', TRUE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'AI response generation' AND d.title = 'Chatbot for customerservice'),
 'Customer',
 'The chatbot should prioritize accurate answers over generating speculative responses.',
 '2026-11-26 15:30:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Human support escalation' AND d.title = 'Chatbot for customerservice'),
 'ProjectManager',
 'Human escalation will be included in the first release.',
 '2026-11-27 11:00:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Data privacy' AND d.title = 'Chatbot for customerservice'),
 'SecurityEngineer',
 'We should make sure sensitive customer data is never exposed in chatbot responses.',
 '2026-11-27 13:45:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Camera integration' AND d.title = 'AI product quality scanner'),
 'HardwareEngineer',
 'The camera hardware has been selected. We are currently testing its positioning.',
 '2026-11-28 09:00:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Image processing' AND d.title = 'AI product quality scanner'),
 'AI Engineer',
 'Image preprocessing will be necessary to ensure consistent results under different lighting conditions.',
 '2026-11-28 10:30:00+01', '2027-02-05', TRUE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'AI quality detection' AND d.title = 'AI product quality scanner'),
 'Customer',
 'The AI should be able to detect even small signs of rot that are not immediately visible.',
 '2026-11-28 12:00:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Defect classification' AND d.title = 'AI product quality scanner'),
 'AI Engineer',
 'We need a dataset containing examples of all relevant potato defects before training the classification model.',
 '2026-11-29 08:45:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Conveyor belt integration' AND d.title = 'AI product quality scanner'),
 'HardwareEngineer',
 'The rejection mechanism needs to be synchronized with the detection system to avoid removing the wrong potato.',
 '2026-11-29 11:20:00+01', '2027-03-10', TRUE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Detection dashboard' AND d.title = 'AI product quality scanner'),
 'ProjectManager',
 'The dashboard should also be usable by operators who do not have technical knowledge.',
 '2026-11-29 14:15:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Processing performance' AND d.title = 'AI product quality scanner'),
 'Developer',
 'Performance testing will be conducted using the actual conveyor belt speed.',
 '2026-11-30 09:15:00+01', NULL, FALSE),

((SELECT r.id FROM requirements r JOIN deals d ON d.id = r.deal_id
  WHERE r.title = 'Accuracy monitoring' AND d.title = 'AI product quality scanner'),
 'AI Engineer',
 'We should collect feedback from operators to continuously improve the accuracy of the model.',
 '2026-11-30 13:30:00+01', NULL, FALSE);
