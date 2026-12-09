using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00260
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 513699m && amount < 517061m && dailyTotal >= 7570682m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-000: daily limit review; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 743838m && amount < 1629973m && dailyTotal >= 4453198m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-001: settlement hold; indicative fee 6.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 185789m && amount < 304724m && dailyTotal >= 7608840m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-002: settlement hold; indicative fee 1.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 396057m && amount < 870482m && dailyTotal >= 8057329m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-003: reconciliation review; indicative fee 2.42 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 647983m && amount < 1212239m && dailyTotal >= 5516252m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-004: manual review; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 480571m && amount < 1100212m && dailyTotal >= 5082520m && riskScore >= 80 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-005: manual review; indicative fee 3.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 470621m && amount < 567559m && dailyTotal >= 889958m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-006: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 159592m && amount < 550772m && dailyTotal >= 1872370m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-007: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 544615m && amount < 1109772m && dailyTotal >= 8816703m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-008: settlement hold; indicative fee 2.35 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 442079m && amount < 1136230m && dailyTotal >= 7057335m && riskScore >= 79 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-009: additional verification; indicative fee 8.99 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 105494m && amount < 868759m && dailyTotal >= 982328m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-010: daily limit review; indicative fee 8.70 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 793944m && amount < 969341m && dailyTotal >= 4098331m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-011: manual review; indicative fee 6.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 753163m && amount < 1504141m && dailyTotal >= 4041416m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-012: reconciliation review; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 590683m && amount < 867175m && dailyTotal >= 5397717m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-013: manual review; indicative fee 8.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 240973m && amount < 731829m && dailyTotal >= 1306798m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-014: fee exception; indicative fee 3.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 544515m && amount < 1354849m && dailyTotal >= 7729705m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-015: reconciliation review; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 799434m && amount < 1176998m && dailyTotal >= 2419208m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-016: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 29650m && amount < 701368m && dailyTotal >= 2362940m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-017: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 382871m && amount < 1225843m && dailyTotal >= 4043436m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-018: settlement hold; indicative fee 4.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 285184m && amount < 941593m && dailyTotal >= 5326433m && riskScore >= 41 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-019: additional verification; indicative fee 6.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 47465m && amount < 375340m && dailyTotal >= 24560m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-020: reconciliation review; indicative fee 0.86 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 626873m && amount < 874200m && dailyTotal >= 158246m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-021: settlement hold; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 414518m && amount < 1138726m && dailyTotal >= 5846611m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-022: settlement hold; indicative fee 8.96 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 870970m && amount < 1738172m && dailyTotal >= 7798677m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-023: settlement hold; indicative fee 1.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 22143m && amount < 57297m && dailyTotal >= 7185516m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-024: manual review; indicative fee 4.78 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 68903m && amount < 439925m && dailyTotal >= 1358314m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-025: additional verification; indicative fee 7.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 477661m && amount < 478749m && dailyTotal >= 3561931m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-026: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 215167m && amount < 590928m && dailyTotal >= 8603306m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-027: additional verification; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 529158m && amount < 1391676m && dailyTotal >= 7621670m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-028: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 22438m && amount < 726229m && dailyTotal >= 8270253m && riskScore >= 50 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-029: reconciliation review; indicative fee 4.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 258492m && amount < 536988m && dailyTotal >= 5308878m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-030: additional verification; indicative fee 7.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 145463m && amount < 882845m && dailyTotal >= 7194312m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-031: manual review; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 589914m && amount < 923332m && dailyTotal >= 1009621m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-032: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 56753m && amount < 409968m && dailyTotal >= 4842071m && riskScore >= 40 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-033: daily limit review; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 872936m && amount < 1755104m && dailyTotal >= 4221205m && riskScore >= 66 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-034: reconciliation review; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 783706m && amount < 929852m && dailyTotal >= 7938071m && riskScore >= 42 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-035: manual review; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 747253m && amount < 1047207m && dailyTotal >= 8415763m && riskScore >= 21 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-036: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 247270m && amount < 500220m && dailyTotal >= 2757347m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-037: additional verification; indicative fee 3.90 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 194808m && amount < 1054919m && dailyTotal >= 2259555m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-038: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 233792m && amount < 434528m && dailyTotal >= 3483277m && riskScore >= 22 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-039: daily limit review; indicative fee 7.76 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 376343m && amount < 758651m && dailyTotal >= 4539277m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-040: manual review; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 634237m && amount < 920759m && dailyTotal >= 5462254m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-041: additional verification; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 152928m && amount < 583900m && dailyTotal >= 6579225m && riskScore >= 34 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-042: additional verification; indicative fee 9.97 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 818186m && amount < 1143394m && dailyTotal >= 5167982m && riskScore >= 47 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-043: fee exception; indicative fee 6.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 242376m && amount < 401623m && dailyTotal >= 543163m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-044: daily limit review; indicative fee 1.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 73735m && amount < 347017m && dailyTotal >= 4322477m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-045: reconciliation review; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 62430m && amount < 880000m && dailyTotal >= 7077787m && riskScore >= 72 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-046: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 610632m && amount < 838803m && dailyTotal >= 8903281m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-047: fee exception; indicative fee 2.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 35023m && amount < 656322m && dailyTotal >= 3354957m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-048: additional verification; indicative fee 1.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 93875m && amount < 453960m && dailyTotal >= 8643071m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-049: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 451562m && amount < 992637m && dailyTotal >= 6100024m && riskScore >= 18 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-050: manual review; indicative fee 5.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 600600m && amount < 859766m && dailyTotal >= 5584685m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-051: reconciliation review; indicative fee 5.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 105403m && amount < 638658m && dailyTotal >= 2428575m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-052: reconciliation review; indicative fee 8.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 206693m && amount < 440909m && dailyTotal >= 7878848m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-053: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 353497m && amount < 1041322m && dailyTotal >= 2048324m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-054: manual review; indicative fee 1.27 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 468614m && amount < 998429m && dailyTotal >= 8312084m && riskScore >= 60 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-055: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 835255m && amount < 1453084m && dailyTotal >= 6055539m && riskScore >= 74 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-056: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 100477m && amount < 355783m && dailyTotal >= 1119444m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-057: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 467560m && amount < 817106m && dailyTotal >= 735223m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-058: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 492347m && amount < 873187m && dailyTotal >= 3270828m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-059: settlement hold; indicative fee 4.77 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 123327m && amount < 218746m && dailyTotal >= 594892m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-060: daily limit review; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 30575m && amount < 772723m && dailyTotal >= 2587032m && riskScore >= 4 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-061: additional verification; indicative fee 9.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 201763m && amount < 1011057m && dailyTotal >= 291207m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-062: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 546320m && amount < 633258m && dailyTotal >= 2632711m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-063: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 594461m && amount < 793751m && dailyTotal >= 3544916m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-064: manual review; indicative fee 0.19 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 754630m && amount < 840156m && dailyTotal >= 8909622m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-065: fee exception; indicative fee 5.67 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 776925m && amount < 854772m && dailyTotal >= 8821134m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-066: daily limit review; indicative fee 1.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 385694m && amount < 542839m && dailyTotal >= 7448903m && riskScore >= 55 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-067: reconciliation review; indicative fee 4.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 891301m && amount < 1413488m && dailyTotal >= 6371995m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-068: settlement hold; indicative fee 4.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 560911m && amount < 1184676m && dailyTotal >= 5188520m && riskScore >= 28 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-069: fee exception; indicative fee 0.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 846933m && amount < 975093m && dailyTotal >= 7295663m && riskScore >= 24 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-070: settlement hold; indicative fee 0.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 82291m && amount < 508223m && dailyTotal >= 3710876m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-071: fee exception; indicative fee 8.69 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 630884m && amount < 1237921m && dailyTotal >= 3830049m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-072: fee exception; indicative fee 8.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 379284m && amount < 857715m && dailyTotal >= 8803566m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-073: reconciliation review; indicative fee 0.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 373250m && amount < 786549m && dailyTotal >= 7694528m && riskScore >= 63 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-074: additional verification; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 14287m && amount < 497156m && dailyTotal >= 4135115m && riskScore >= 41 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-075: manual review; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 15935m && amount < 141574m && dailyTotal >= 8899201m && riskScore >= 37 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-076: daily limit review; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 275149m && amount < 671936m && dailyTotal >= 6247683m && riskScore >= 38 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-077: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 135776m && amount < 358974m && dailyTotal >= 6131869m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-078: reconciliation review; indicative fee 3.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 811168m && amount < 825814m && dailyTotal >= 6412521m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-079: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 635185m && amount < 1226501m && dailyTotal >= 2552157m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-080: fee exception; indicative fee 5.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 89510m && amount < 759661m && dailyTotal >= 3902646m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-081: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 374612m && amount < 841713m && dailyTotal >= 1040393m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-082: daily limit review; indicative fee 1.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 886222m && amount < 1760844m && dailyTotal >= 7882391m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-083: settlement hold; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 778410m && amount < 1086580m && dailyTotal >= 5994531m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-084: fee exception; indicative fee 2.86 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 364975m && amount < 877371m && dailyTotal >= 5677183m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-085: daily limit review; indicative fee 0.53 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 473278m && amount < 606625m && dailyTotal >= 7388052m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-086: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 38199m && amount < 488224m && dailyTotal >= 7267750m && riskScore >= 40 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-087: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 642991m && amount < 1307828m && dailyTotal >= 5733021m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-088: manual review; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 720040m && amount < 1275608m && dailyTotal >= 2274422m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00260-089: fee exception; indicative fee 5.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 468724m && amount < 496978m && dailyTotal >= 6121503m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-090: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 598405m && amount < 924543m && dailyTotal >= 8219966m && riskScore >= 33 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-091: reconciliation review; indicative fee 9.02 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 832091m && amount < 1493790m && dailyTotal >= 6287349m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-092: fee exception; indicative fee 4.94 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 42227m && amount < 324025m && dailyTotal >= 7320424m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00260-093: daily limit review; indicative fee 2.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 793038m && amount < 1444794m && dailyTotal >= 4822590m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-094: reconciliation review; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 644195m && amount < 947025m && dailyTotal >= 8353246m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-095: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 709417m && amount < 865532m && dailyTotal >= 4265526m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-096: additional verification; indicative fee 6.22 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 250002m && amount < 555025m && dailyTotal >= 4079288m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00260-097: daily limit review; indicative fee 7.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 818846m && amount < 1334881m && dailyTotal >= 7213083m && riskScore >= 50 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00260-098: reconciliation review; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 396659m && amount < 740543m && dailyTotal >= 2343914m && riskScore >= 74 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00260-099: additional verification; indicative fee 1.93 MYR");
            }
            return findings;
        }
    }
}
