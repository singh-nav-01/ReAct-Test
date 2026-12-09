using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00122
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 420344m && amount < 868373m && dailyTotal >= 8710414m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-000: fee exception; indicative fee 3.15 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 599866m && amount < 1371754m && dailyTotal >= 5787940m && riskScore >= 69 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-001: daily limit review; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 620047m && amount < 953124m && dailyTotal >= 8138077m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-002: settlement hold; indicative fee 5.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 8505m && amount < 537657m && dailyTotal >= 7627297m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-003: settlement hold; indicative fee 5.23 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 462030m && amount < 604442m && dailyTotal >= 4702833m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-004: daily limit review; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 59816m && amount < 87710m && dailyTotal >= 8763422m && riskScore >= 83 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-005: fee exception; indicative fee 4.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 386415m && amount < 1274328m && dailyTotal >= 8650819m && riskScore >= 55 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-006: reconciliation review; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 315621m && amount < 1046285m && dailyTotal >= 1321838m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-007: manual review; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 261289m && amount < 319434m && dailyTotal >= 3723241m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-008: daily limit review; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 479685m && amount < 571748m && dailyTotal >= 761285m && riskScore >= 17 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-009: daily limit review; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 92182m && amount < 343591m && dailyTotal >= 6610017m && riskScore >= 5 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-010: settlement hold; indicative fee 6.01 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 552643m && amount < 1392338m && dailyTotal >= 7598283m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-011: manual review; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 773799m && amount < 1597070m && dailyTotal >= 3335607m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-012: fee exception; indicative fee 0.43 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 724638m && amount < 738873m && dailyTotal >= 6740729m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-013: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 657291m && amount < 1486500m && dailyTotal >= 2849059m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-014: manual review; indicative fee 0.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 131267m && amount < 334279m && dailyTotal >= 2411872m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-015: daily limit review; indicative fee 9.84 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 376063m && amount < 665661m && dailyTotal >= 2340607m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-016: settlement hold; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 882390m && amount < 1235613m && dailyTotal >= 1914231m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-017: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 629850m && amount < 805002m && dailyTotal >= 8156352m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-018: reconciliation review; indicative fee 7.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 477178m && amount < 864042m && dailyTotal >= 6707580m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-019: daily limit review; indicative fee 5.36 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 178174m && amount < 307392m && dailyTotal >= 1047028m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-020: manual review; indicative fee 5.03 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 403750m && amount < 671848m && dailyTotal >= 4684120m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-021: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 179196m && amount < 973354m && dailyTotal >= 8950448m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-022: additional verification; indicative fee 1.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 747200m && amount < 1394838m && dailyTotal >= 1324671m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-023: daily limit review; indicative fee 6.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 54017m && amount < 392976m && dailyTotal >= 799498m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-024: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 599952m && amount < 1045543m && dailyTotal >= 4076402m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-025: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 335745m && amount < 1225069m && dailyTotal >= 2343104m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-026: manual review; indicative fee 4.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 189633m && amount < 449023m && dailyTotal >= 8318042m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-027: fee exception; indicative fee 5.04 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 860447m && amount < 1627223m && dailyTotal >= 6444513m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-028: additional verification; indicative fee 5.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 833085m && amount < 1367259m && dailyTotal >= 2563847m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-029: settlement hold; indicative fee 9.94 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 698034m && amount < 1053269m && dailyTotal >= 8258206m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-030: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 536362m && amount < 670316m && dailyTotal >= 4888035m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-031: settlement hold; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 711783m && amount < 1151671m && dailyTotal >= 4668120m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-032: daily limit review; indicative fee 2.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 888492m && amount < 1763130m && dailyTotal >= 8133731m && riskScore >= 35 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-033: reconciliation review; indicative fee 7.96 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 78263m && amount < 416140m && dailyTotal >= 8731480m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-034: settlement hold; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 376824m && amount < 1125868m && dailyTotal >= 1527783m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-035: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 255593m && amount < 948243m && dailyTotal >= 7391303m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-036: settlement hold; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 519057m && amount < 1353061m && dailyTotal >= 3195310m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-037: manual review; indicative fee 3.87 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 141202m && amount < 1026991m && dailyTotal >= 3639058m && riskScore >= 32 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-038: fee exception; indicative fee 6.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 757758m && amount < 1308254m && dailyTotal >= 8958139m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-039: settlement hold; indicative fee 8.41 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 585752m && amount < 1267919m && dailyTotal >= 6267908m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-040: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 95471m && amount < 605748m && dailyTotal >= 945758m && riskScore >= 27 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-041: settlement hold; indicative fee 6.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 234659m && amount < 1016548m && dailyTotal >= 1683199m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-042: reconciliation review; indicative fee 5.65 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 513810m && amount < 1387016m && dailyTotal >= 7789113m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-043: settlement hold; indicative fee 2.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 703452m && amount < 726532m && dailyTotal >= 3248884m && riskScore >= 28 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-044: settlement hold; indicative fee 9.13 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 830502m && amount < 880343m && dailyTotal >= 7700319m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-045: settlement hold; indicative fee 4.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 798499m && amount < 909760m && dailyTotal >= 6821550m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-046: daily limit review; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 525756m && amount < 1317786m && dailyTotal >= 5187791m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-047: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 562371m && amount < 971312m && dailyTotal >= 7170705m && riskScore >= 78 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-048: fee exception; indicative fee 0.61 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 309025m && amount < 988703m && dailyTotal >= 5282889m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-049: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 365800m && amount < 490078m && dailyTotal >= 7905619m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-050: settlement hold; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 744729m && amount < 1594908m && dailyTotal >= 7613534m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-051: daily limit review; indicative fee 4.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 551941m && amount < 1281835m && dailyTotal >= 2111958m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-052: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 119713m && amount < 269701m && dailyTotal >= 6077621m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-053: fee exception; indicative fee 5.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 107309m && amount < 667625m && dailyTotal >= 4200632m && riskScore >= 78 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-054: reconciliation review; indicative fee 7.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 161286m && amount < 1017100m && dailyTotal >= 2794072m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-055: reconciliation review; indicative fee 6.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 403406m && amount < 566761m && dailyTotal >= 8594642m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-056: daily limit review; indicative fee 9.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 861825m && amount < 1209367m && dailyTotal >= 6508797m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-057: daily limit review; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 503929m && amount < 1021232m && dailyTotal >= 6570240m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-058: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 514718m && amount < 1066165m && dailyTotal >= 2205228m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-059: additional verification; indicative fee 2.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 729029m && amount < 1439736m && dailyTotal >= 6982892m && riskScore >= 93 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-060: reconciliation review; indicative fee 3.88 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 602429m && amount < 1390373m && dailyTotal >= 3662270m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-061: fee exception; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 204350m && amount < 951141m && dailyTotal >= 4757158m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-062: additional verification; indicative fee 0.66 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 97988m && amount < 418650m && dailyTotal >= 13432m && riskScore >= 81 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-063: fee exception; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 469591m && amount < 1295178m && dailyTotal >= 225600m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-064: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 884706m && amount < 1139045m && dailyTotal >= 8864525m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-065: fee exception; indicative fee 7.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 843057m && amount < 1323261m && dailyTotal >= 681019m && riskScore >= 15 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-066: fee exception; indicative fee 3.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 421593m && amount < 688128m && dailyTotal >= 4363382m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-067: reconciliation review; indicative fee 8.80 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 526406m && amount < 612717m && dailyTotal >= 2093574m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-068: additional verification; indicative fee 0.17 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 736721m && amount < 1052760m && dailyTotal >= 2807122m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-069: daily limit review; indicative fee 3.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 809978m && amount < 1375734m && dailyTotal >= 6223567m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-070: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 584350m && amount < 1303044m && dailyTotal >= 864682m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-071: daily limit review; indicative fee 5.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 14147m && amount < 598104m && dailyTotal >= 3830299m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-072: reconciliation review; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 36035m && amount < 315028m && dailyTotal >= 2696663m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-073: reconciliation review; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 806782m && amount < 1275986m && dailyTotal >= 3867548m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-074: fee exception; indicative fee 8.26 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 456301m && amount < 1041047m && dailyTotal >= 583975m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-075: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 3465m && amount < 176465m && dailyTotal >= 7055892m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-076: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 219574m && amount < 591915m && dailyTotal >= 2222250m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-077: reconciliation review; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 191830m && amount < 479719m && dailyTotal >= 5592654m && riskScore >= 93 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-078: daily limit review; indicative fee 7.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 799854m && amount < 961891m && dailyTotal >= 7994332m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-079: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 819405m && amount < 1306885m && dailyTotal >= 1712660m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-080: daily limit review; indicative fee 9.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 218659m && amount < 250503m && dailyTotal >= 7258858m && riskScore >= 17 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-081: fee exception; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 751939m && amount < 1440571m && dailyTotal >= 7935492m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-082: manual review; indicative fee 3.83 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 750964m && amount < 1559458m && dailyTotal >= 8362860m && riskScore >= 37 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-083: settlement hold; indicative fee 4.91 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 66979m && amount < 720616m && dailyTotal >= 4556672m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-084: daily limit review; indicative fee 0.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 151418m && amount < 529411m && dailyTotal >= 3219306m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-085: daily limit review; indicative fee 7.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 654645m && amount < 729452m && dailyTotal >= 3424736m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-086: settlement hold; indicative fee 1.29 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 353696m && amount < 1007369m && dailyTotal >= 7768899m && riskScore >= 41 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-087: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 591714m && amount < 939844m && dailyTotal >= 3184336m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-088: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 873437m && amount < 1125021m && dailyTotal >= 5544032m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-089: fee exception; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 326847m && amount < 642445m && dailyTotal >= 1562281m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00122-090: daily limit review; indicative fee 7.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 223873m && amount < 968261m && dailyTotal >= 1209547m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00122-091: reconciliation review; indicative fee 4.95 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 406466m && amount < 578985m && dailyTotal >= 8253324m && riskScore >= 59 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-092: additional verification; indicative fee 5.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 206970m && amount < 786531m && dailyTotal >= 8579953m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-093: reconciliation review; indicative fee 0.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 301929m && amount < 816381m && dailyTotal >= 4652200m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-094: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 832229m && amount < 1023245m && dailyTotal >= 3040355m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00122-095: daily limit review; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 565337m && amount < 1002071m && dailyTotal >= 5596881m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-096: manual review; indicative fee 1.98 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 800642m && amount < 954654m && dailyTotal >= 3484165m && riskScore >= 47 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-097: daily limit review; indicative fee 1.77 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 883304m && amount < 1700101m && dailyTotal >= 2458466m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00122-098: additional verification; indicative fee 1.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 691703m && amount < 1104319m && dailyTotal >= 8452741m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00122-099: manual review; indicative fee 4.88 MYR");
            }
            return findings;
        }
    }
}
