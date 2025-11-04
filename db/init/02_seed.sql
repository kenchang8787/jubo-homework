INSERT INTO patients (id, name) VALUES
  (1, '小民'),
  (2, '小美'),
  (3, '阿強'),
  (4, '阿芳'),
  (5, '大衛')
ON CONFLICT (id) DO NOTHING;

INSERT INTO orders (patient_id, message) VALUES
  (1, '超過120請施打8u'),
  (1, '睡前量測並記錄血糖'),
  (2, '餐後兩小時回報血糖'),
  (3, '每日步行30分鐘');
