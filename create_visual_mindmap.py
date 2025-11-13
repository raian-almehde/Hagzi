#!/usr/bin/env python3
# -*- coding: utf-8 -*-

from reportlab.lib.pagesizes import A4, landscape
from reportlab.lib import colors
from reportlab.lib.units import inch
from reportlab.platypus import SimpleDocTemplate, Table, TableStyle, Paragraph, Spacer, PageBreak
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.enums import TA_CENTER, TA_RIGHT, TA_LEFT
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
import arabic_reshaper
from bidi.algorithm import get_display

def arabic_text(text):
    """Helper function to reshape and reorder Arabic text for proper display"""
    reshaped_text = arabic_reshaper.reshape(text)
    return get_display(reshaped_text)

def create_mind_map_pdf():
    # Create PDF
    pdf_file = "/vercel/sandbox/Distributed_Database_MindMap_Visual.pdf"
    doc = SimpleDocTemplate(pdf_file, pagesize=A4,
                           rightMargin=30, leftMargin=30,
                           topMargin=30, bottomMargin=30)

    # Container for elements
    elements = []

    # Styles
    styles = getSampleStyleSheet()

    # Custom styles
    title_style = ParagraphStyle(
        'CustomTitle',
        parent=styles['Title'],
        fontSize=24,
        textColor=colors.HexColor('#1a237e'),
        spaceAfter=30,
        alignment=TA_CENTER
    )

    heading1_style = ParagraphStyle(
        'CustomHeading1',
        parent=styles['Heading1'],
        fontSize=16,
        textColor=colors.HexColor('#0d47a1'),
        spaceAfter=12,
        spaceBefore=12
    )

    heading2_style = ParagraphStyle(
        'CustomHeading2',
        parent=styles['Heading2'],
        fontSize=14,
        textColor=colors.HexColor('#1565c0'),
        spaceAfter=10
    )

    body_style = ParagraphStyle(
        'CustomBody',
        parent=styles['BodyText'],
        fontSize=11,
        spaceAfter=8
    )

    # Title
    title = Paragraph("🗺️ Distributed Database Mind Map<br/>خارطة ذهنية: قواعد البيانات الموزعة", title_style)
    elements.append(title)
    elements.append(Spacer(1, 0.3*inch))

    # 1. Core Concept
    elements.append(Paragraph("🎯 1. Core Concept - المفهوم الأساسي", heading1_style))

    data1 = [
        ['Concept', 'Description'],
        ['Distributed Database', 'Logically related data + Physically distributed across multiple locations'],
        ['Key Idea', '"One logical heart, Multiple physical bodies"']
    ]

    table1 = Table(data1, colWidths=[2*inch, 4*inch])
    table1.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#1565c0')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'LEFT'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 12),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.beige),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
        ('LEFTPADDING', (0, 0), (-1, -1), 10),
    ]))

    elements.append(table1)
    elements.append(Spacer(1, 0.2*inch))

    # 2. Database Types
    elements.append(Paragraph("🏗️ 2. Database Types - أنواع قواعد البيانات", heading1_style))

    data2 = [
        ['Type', 'Location', 'Key Feature', 'Remember As'],
        ['Local 🏠', 'Same location', 'Fast access', 'L = Local (في مكانك)'],
        ['Remote 🌍', 'Different location', 'Network access', 'R = Remote (بعيدة)'],
        ['Distributed 🌐', 'Multiple locations', 'Transparent access', 'D = Distributed (منتشرة)']
    ]

    table2 = Table(data2, colWidths=[1.5*inch, 1.5*inch, 1.8*inch, 1.8*inch])
    table2.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#2e7d32')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.lightgreen),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
    ]))

    elements.append(table2)
    elements.append(Spacer(1, 0.2*inch))

    # 3. Main Classifications
    elements.append(Paragraph("🎨 3. Main Classifications - التصنيفات", heading1_style))

    data3 = [
        ['Type', 'Features', 'Example', 'Management'],
        ['Homogeneous 🟢\n(متجانس)', 'Same DBMS everywhere\nFull compatibility', 'Oracle + Oracle + Oracle', '✅ Easy\n"One Family"'],
        ['Heterogeneous 🔴\n(مختلط)', 'Different DBMS types\nNeeds middleware', 'Oracle + MySQL + SQL Server', '⚠️ Complex\n"United Nations"']
    ]

    table3 = Table(data3, colWidths=[1.5*inch, 2*inch, 2*inch, 1.5*inch])
    table3.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#d32f2f')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (0, 1), colors.lightgreen),
        ('BACKGROUND', (0, 2), (0, 2), colors.Color(1, 0.8, 0.8)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
    ]))

    elements.append(table3)
    elements.append(Spacer(1, 0.2*inch))

    # 4. Key Benefits - FARCE
    elements.append(Paragraph("🎯 4. Key Benefits - المزايا (تذكر: FARCE)", heading1_style))

    data4 = [
        ['Letter', 'Benefit', 'Meaning', 'Icon'],
        ['F', 'Fault Tolerance', 'System continues even if parts fail', '💪'],
        ['A', 'Availability', 'Data always accessible', '✅'],
        ['R', 'Reliability', 'Trustworthy and consistent', '🔒'],
        ['C', 'Control', 'Local control with global access', '🎛️'],
        ['E', 'Efficiency', 'Fast and optimized performance', '⚡']
    ]

    table4 = Table(data4, colWidths=[0.8*inch, 2*inch, 2.5*inch, 0.7*inch])
    table4.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#f57c00')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(1, 0.95, 0.8)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
        ('FONTSIZE', (0, 1), (0, -1), 14),
        ('FONTNAME', (0, 1), (0, -1), 'Helvetica-Bold'),
    ]))

    elements.append(table4)
    elements.append(PageBreak())

    # 5. Database Links
    elements.append(Paragraph("🔗 5. Database Links - الروابط", heading1_style))
    elements.append(Paragraph("Links are bridges between databases 🌉", body_style))

    data5 = [
        ['Link Type', 'SQL Example', 'Description'],
        ['Direct\n(مباشر)', 'SELECT * FROM Dept@sales;', 'Direct connection like phone call'],
        ['Indirect\n(غير مباشر)', 'SELECT * FROM emp@Sales;', 'Through intermediary like switchboard']
    ]

    table5 = Table(data5, colWidths=[1.5*inch, 2.5*inch, 2.5*inch])
    table5.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#5e35b1')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'LEFT'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(0.9, 0.85, 1)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
        ('LEFTPADDING', (0, 0), (-1, -1), 8),
        ('FONTNAME', (1, 1), (1, -1), 'Courier'),
    ]))

    elements.append(table5)
    elements.append(Spacer(1, 0.2*inch))

    # Creating Links
    elements.append(Paragraph("Creating Links - إنشاء الروابط", heading2_style))
    elements.append(Paragraph("<font face='Courier' color='blue'>CREATE DATABASE LINK sales.us.americas.acme.com<br/>USING 'sales_us';</font>", body_style))
    elements.append(Spacer(1, 0.2*inch))

    # 6. Operations Types
    elements.append(Paragraph("💾 6. Operations Types - أنواع العمليات", heading1_style))

    data6 = [
        ['Operation', 'Location', 'Purpose', 'SQL Example'],
        ['Remote Query 🔍', 'One remote DB', 'Fetch data', 'SELECT * FROM scott.dept@sales;'],
        ['Remote Update ✏️', 'One remote DB', 'Modify data', 'UPDATE dept@sales SET loc=\'NY\';'],
        ['Distributed Query 📊', 'Multiple DBs', 'Join data', 'SELECT * FROM emp e, dept@sales d;'],
        ['Distributed Update 🔄', 'Multiple DBs', 'Modify multiple', 'BEGIN...UPDATE...END; COMMIT;']
    ]

    table6 = Table(data6, colWidths=[1.8*inch, 1.3*inch, 1.3*inch, 2.2*inch])
    table6.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#00695c')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'LEFT'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 10),
        ('FONTSIZE', (0, 1), (-1, -1), 9),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(0.8, 1, 0.95)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
        ('LEFTPADDING', (0, 0), (-1, -1), 6),
        ('FONTNAME', (3, 1), (3, -1), 'Courier'),
    ]))

    elements.append(table6)
    elements.append(Spacer(1, 0.2*inch))

    # 7. Transparency
    elements.append(Paragraph("🎭 7. Transparency - الشفافية", heading1_style))

    data7 = [
        ['What User Sees', 'What Really Happens'],
        ['One single database 👤', '10 distributed databases across the world 💻🌍'],
        ['Simple SELECT query', 'Complex coordination between multiple servers'],
        ['SELECT * FROM employees;', 'Queries 5 different servers + merges results']
    ]

    table7 = Table(data7, colWidths=[3*inch, 3.5*inch])
    table7.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#6a1b9a')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(0.95, 0.9, 1)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
    ]))

    elements.append(table7)
    elements.append(Spacer(1, 0.15*inch))
    elements.append(Paragraph("💡 <b>Remember:</b> Like a magician hiding tricks - user sees magic, not the tools!", body_style))
    elements.append(PageBreak())

    # 8. User Categories
    elements.append(Paragraph("👥 8. User Categories - الفئات المستخدمة", heading1_style))

    data8 = [
        ['Role', 'Responsibilities', 'Access Level', 'Icon'],
        ['DBA\n(Database Admin)', 'Create links\nManage permissions\nBackup', '🔓 Full Control', '🔧'],
        ['Designer', 'Design tables\nDefine relationships\nNormalization', '📝 Design', '🎨'],
        ['End User', 'Queries\nReports\nData entry', '📖 Read/Write', '👤'],
        ['Systems Analyst', 'Analyze requirements\nPlanning', '📊 Planning', '💼'],
        ['Programmer', 'Write applications\nComplex queries', '⌨️ Development', '💻']
    ]

    table8 = Table(data8, colWidths=[1.3*inch, 1.8*inch, 1.3*inch, 0.6*inch])
    table8.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#c62828')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 10),
        ('FONTSIZE', (0, 1), (-1, -1), 9),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(1, 0.9, 0.9)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
    ]))

    elements.append(table8)
    elements.append(Spacer(1, 0.2*inch))

    # 9. Requirements - RAIN
    elements.append(Paragraph("🎯 9. Core Requirements - المتطلبات (تذكر: RAIN)", heading1_style))

    data9 = [
        ['Letter', 'Requirement', 'Description', 'Icon'],
        ['R', 'Replication', 'Multiple copies for backup', '📋'],
        ['A', 'Autonomy', 'Local independence', '🔓'],
        ['I', 'Integration', 'Seamless connection', '🔗'],
        ['N', 'Naming', 'Unique names for all DBs', '📛']
    ]

    table9 = Table(data9, colWidths=[0.8*inch, 1.8*inch, 2.7*inch, 0.7*inch])
    table9.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#00838f')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(0.8, 0.95, 1)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
        ('FONTSIZE', (0, 1), (0, -1), 14),
        ('FONTNAME', (0, 1), (0, -1), 'Helvetica-Bold'),
    ]))

    elements.append(table9)
    elements.append(Spacer(1, 0.2*inch))

    # 10. Naming Convention
    elements.append(Paragraph("📛 10. Global Naming Convention", heading1_style))
    elements.append(Paragraph("<font face='Courier' color='green'><b>Format:</b> [database].[domain].[region].[organization]<br/><br/><b>Example:</b> sales.us.americas.acme_auto.com<br/>  ↓      ↓     ↓         ↓<br/>  DB   Country Region   Org</font>", body_style))
    elements.append(Spacer(1, 0.2*inch))

    # 11. Comparison Table
    elements.append(Paragraph("📊 11. Comparison Table - جدول المقارنات", heading1_style))

    data10 = [
        ['Feature', 'Local', 'Remote', 'Distributed'],
        ['Location', '🏠 One place', '🌍 Far place', '🌐 Multiple places'],
        ['Speed', '⚡⚡⚡ Very fast', '⚡⚡ Medium', '⚡ Depends on network'],
        ['Complexity', '🟢 Simple', '🟡 Medium', '🔴 Complex'],
        ['Availability', '🔴 Low', '🟡 Medium', '🟢 High'],
        ['Cost', '💰 Low', '💰💰 Medium', '💰💰💰 High']
    ]

    table10 = Table(data10, colWidths=[1.5*inch, 1.7*inch, 1.7*inch, 1.7*inch])
    table10.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#1565c0')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('FONTSIZE', (0, 1), (-1, -1), 10),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.lightblue),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
    ]))

    elements.append(table10)
    elements.append(PageBreak())

    # 12. Exam Focus Points
    elements.append(Paragraph("⭐ 12. Exam Focus Points - نقاط الامتحان المهمة", heading1_style))

    data11 = [
        ['Question', 'Answer'],
        ['Q1: Homogeneous vs Heterogeneous?', 'Homogeneous = Same DBMS\nHeterogeneous = Different DBMS types'],
        ['Q2: How to create Database Link?', 'CREATE DATABASE LINK [name]\nUSING \'[service]\';'],
        ['Q3: What is Transparency?', 'User doesn\'t need to know physical\ndistribution of data'],
        ['Q4: Types of distributed operations?', 'Remote Query, Remote Update,\nDistributed Query, Distributed Update'],
        ['Q5: Why use Distributed DB?', 'High availability, Reliability,\nPerformance, Local control']
    ]

    table11 = Table(data11, colWidths=[2.5*inch, 4*inch])
    table11.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#d84315')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'LEFT'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('FONTSIZE', (0, 1), (-1, -1), 9),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(1, 0.95, 0.9)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'TOP'),
        ('LEFTPADDING', (0, 0), (-1, -1), 8),
        ('TOPPADDING', (0, 1), (-1, -1), 8),
        ('BOTTOMPADDING', (0, 1), (-1, -1), 8),
    ]))

    elements.append(table11)
    elements.append(Spacer(1, 0.3*inch))

    # 13. Memory Techniques
    elements.append(Paragraph("🧠 13. Memory Techniques - تقنيات الحفظ", heading1_style))

    data12 = [
        ['Concept', 'Visual Association', 'Mnemonic'],
        ['Distributed', '🌍 World Map', 'D = Distributed everywhere'],
        ['Link', '🌉 Bridge', 'L = Links databases together'],
        ['Transparency', '👻 Ghost (invisible)', 'T = Transparent/Hidden'],
        ['Remote', '🚀 Rocket (far)', 'R = Remote/Far away'],
        ['Query', '🔍 Magnifying glass', 'Q = Question/Query'],
        ['FARCE', '💪✅🔒🎛️⚡', 'Fault-Availability-Reliability-Control-Efficiency']
    ]

    table12 = Table(data12, colWidths=[1.5*inch, 2*inch, 3*inch])
    table12.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#7b1fa2')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('FONTSIZE', (0, 1), (-1, -1), 10),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(0.95, 0.9, 1)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
    ]))

    elements.append(table12)
    elements.append(Spacer(1, 0.3*inch))

    # 14. Golden Rules
    elements.append(Paragraph("✅ 14. Golden Rules - القواعد الذهبية", heading1_style))

    data13 = [
        ['#', 'Rule', 'Importance'],
        ['1', 'Unique name for each database', '⭐⭐⭐⭐⭐'],
        ['2', 'Link for each remote connection', '⭐⭐⭐⭐⭐'],
        ['3', 'Complete transparency for users', '⭐⭐⭐⭐'],
        ['4', 'Always COMMIT distributed transactions', '⭐⭐⭐⭐⭐'],
        ['5', 'Maintain regular backups', '⭐⭐⭐⭐⭐']
    ]

    table13 = Table(data13, colWidths=[0.5*inch, 4*inch, 2*inch])
    table13.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#fbc02d')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.black),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(1, 0.98, 0.8)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
    ]))

    elements.append(table13)
    elements.append(PageBreak())

    # 15. Study Techniques
    elements.append(Paragraph("💡 15. Smart Study Techniques - تقنيات الدراسة الذكية", heading1_style))

    data14 = [
        ['Technique', 'Method', 'Benefit'],
        ['Pomodoro ⏰', '25 min study + 5 min break', 'Better focus and retention'],
        ['Feynman 🎓', 'Explain in simple words', 'Deep understanding'],
        ['Spaced Repetition 🔄', 'Review: Day 1, 2, 4, 7, 14', 'Long-term memory'],
        ['Mind Mapping 🗺️', 'Visual connections', 'See big picture'],
        ['Active Recall 🧠', 'Test yourself frequently', 'Strong memory']
    ]

    table14 = Table(data14, colWidths=[2*inch, 2.3*inch, 2.2*inch])
    table14.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#0277bd')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 11),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(0.85, 0.95, 1)),
        ('GRID', (0, 0), (-1, -1), 1, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
    ]))

    elements.append(table14)
    elements.append(Spacer(1, 0.3*inch))

    # 16. Quick Review Checklist
    elements.append(Paragraph("✅ 16. Quick Review Checklist - قائمة المراجعة السريعة", heading1_style))

    checklist = [
        "□ I know the difference between Local, Remote, and Distributed databases",
        "□ I understand Homogeneous vs Heterogeneous DDB",
        "□ I can create Database Links using SQL",
        "□ I know the four types of distributed operations",
        "□ I understand the concept of Transparency",
        "□ I know the Client/Server architecture",
        "□ I understand the role of Data Dictionary",
        "□ I remember the benefits (FARCE)",
        "□ I can write Remote Query statements",
        "□ I understand Global Naming Convention"
    ]

    for item in checklist:
        elements.append(Paragraph(f"<font size=10>{item}</font>", body_style))

    elements.append(Spacer(1, 0.3*inch))

    # 17. Final Summary
    elements.append(Paragraph("🎓 17. Final Summary - الخلاصة النهائية", heading1_style))

    summary_data = [
        ['Key Point', 'Summary'],
        ['Definition', 'Distributed Database = Geographically distributed data + Appears as one unit'],
        ['Goal', 'High availability + Reliability + Better performance'],
        ['Mechanism', 'Links + Transparency + Distributed transactions'],
        ['Formula', 'DDB = (Data₁ + Data₂ + ... + Dataₙ) × Links × Transparency']
    ]

    summary_table = Table(summary_data, colWidths=[1.5*inch, 5*inch])
    summary_table.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#2e7d32')),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'LEFT'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTSIZE', (0, 0), (-1, 0), 12),
        ('FONTSIZE', (0, 1), (-1, -1), 10),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 12),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(0.9, 1, 0.9)),
        ('GRID', (0, 0), (-1, -1), 2, colors.black),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
        ('LEFTPADDING', (0, 0), (-1, -1), 10),
        ('TOPPADDING', (0, 1), (-1, -1), 8),
        ('BOTTOMPADDING', (0, 1), (-1, -1), 8),
    ]))

    elements.append(summary_table)
    elements.append(Spacer(1, 0.4*inch))

    # 18. Final Message
    final_box = [
        ['🏆 Success Strategy 🏆'],
        [''],
        ['📚 Repetition + 💡 Understanding + ✍️ Practice = 🎯 Mastery'],
        [''],
        ['"Practice Makes Perfect"'],
        [''],
        ['🌟 Good Luck with Your Studies! 🌟']
    ]

    final_table = Table(final_box, colWidths=[6.5*inch])
    final_table.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), colors.HexColor('#1565c0')),
        ('BACKGROUND', (0, 1), (-1, -1), colors.Color(0.9, 0.95, 1)),
        ('TEXTCOLOR', (0, 0), (-1, 0), colors.whitesmoke),
        ('ALIGN', (0, 0), (-1, -1), 'CENTER'),
        ('FONTNAME', (0, 0), (-1, 0), 'Helvetica-Bold'),
        ('FONTNAME', (0, 2), (0, 2), 'Helvetica-Bold'),
        ('FONTNAME', (0, 4), (0, 4), 'Helvetica-Oblique'),
        ('FONTSIZE', (0, 0), (-1, 0), 16),
        ('FONTSIZE', (0, 2), (0, 2), 14),
        ('FONTSIZE', (0, 4), (0, 4), 12),
        ('FONTSIZE', (0, 6), (0, 6), 14),
        ('BOTTOMPADDING', (0, 0), (-1, 0), 15),
        ('TOPPADDING', (0, 0), (-1, 0), 15),
        ('BOTTOMPADDING', (0, 6), (-1, -1), 15),
        ('TOPPADDING', (0, 6), (-1, -1), 15),
        ('BOX', (0, 0), (-1, -1), 3, colors.HexColor('#1565c0')),
        ('VALIGN', (0, 0), (-1, -1), 'MIDDLE'),
    ]))

    elements.append(final_table)

    # Build PDF
    doc.build(elements)
    print(f"✅ PDF created successfully: {pdf_file}")
    return pdf_file

if __name__ == "__main__":
    create_mind_map_pdf()
