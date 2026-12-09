using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00267
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 10282m && amount < 808457m && dailyTotal >= 707071m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-000: reconciliation review; indicative fee 4.37 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 258297m && amount < 434306m && dailyTotal >= 4909525m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-001: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 548892m && amount < 767854m && dailyTotal >= 1212426m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-002: additional verification; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 525955m && amount < 665419m && dailyTotal >= 8675511m && riskScore >= 19 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-003: fee exception; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 776532m && amount < 1492682m && dailyTotal >= 2682226m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-004: reconciliation review; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 787557m && amount < 1227167m && dailyTotal >= 2860023m && riskScore >= 92 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-005: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 875277m && amount < 1239294m && dailyTotal >= 6866915m && riskScore >= 42 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-006: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 866583m && amount < 1019019m && dailyTotal >= 2251964m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-007: manual review; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 816709m && amount < 894128m && dailyTotal >= 6572079m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-008: additional verification; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 269468m && amount < 896424m && dailyTotal >= 4718651m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-009: daily limit review; indicative fee 2.75 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 770785m && amount < 822624m && dailyTotal >= 4683346m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-010: additional verification; indicative fee 1.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 381428m && amount < 1233835m && dailyTotal >= 5788733m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-011: settlement hold; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 643425m && amount < 1317983m && dailyTotal >= 1120177m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-012: manual review; indicative fee 2.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 613825m && amount < 1207794m && dailyTotal >= 1270164m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-013: reconciliation review; indicative fee 2.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 126135m && amount < 350324m && dailyTotal >= 3032122m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-014: reconciliation review; indicative fee 5.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 130170m && amount < 847270m && dailyTotal >= 5522111m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-015: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 328990m && amount < 549788m && dailyTotal >= 173633m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-016: daily limit review; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 718672m && amount < 1211646m && dailyTotal >= 2965302m && riskScore >= 89 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-017: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 456513m && amount < 1058906m && dailyTotal >= 1335168m && riskScore >= 68 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-018: additional verification; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 96615m && amount < 983073m && dailyTotal >= 7741256m && riskScore >= 47 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-019: reconciliation review; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 25477m && amount < 647283m && dailyTotal >= 528553m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-020: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 3554m && amount < 113481m && dailyTotal >= 4405505m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-021: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 116280m && amount < 739547m && dailyTotal >= 6980368m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-022: additional verification; indicative fee 4.86 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 345015m && amount < 1072973m && dailyTotal >= 7251506m && riskScore >= 40 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-023: settlement hold; indicative fee 9.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 171585m && amount < 920310m && dailyTotal >= 2404440m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-024: additional verification; indicative fee 8.15 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 166434m && amount < 378464m && dailyTotal >= 7662935m && riskScore >= 67 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-025: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 317383m && amount < 862216m && dailyTotal >= 6788459m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-026: daily limit review; indicative fee 0.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 558025m && amount < 1385269m && dailyTotal >= 6258349m && riskScore >= 76 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-027: settlement hold; indicative fee 8.98 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 247374m && amount < 738414m && dailyTotal >= 6905290m && riskScore >= 58 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-028: daily limit review; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 711565m && amount < 835753m && dailyTotal >= 8644687m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-029: manual review; indicative fee 5.72 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 22413m && amount < 401512m && dailyTotal >= 1149345m && riskScore >= 58 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-030: additional verification; indicative fee 5.77 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 707529m && amount < 1044692m && dailyTotal >= 4620257m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-031: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 595650m && amount < 1434660m && dailyTotal >= 4883546m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-032: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 899966m && amount < 957601m && dailyTotal >= 3982705m && riskScore >= 60 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-033: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 273453m && amount < 496920m && dailyTotal >= 7644719m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-034: additional verification; indicative fee 9.91 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 791827m && amount < 866014m && dailyTotal >= 7336875m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-035: daily limit review; indicative fee 3.23 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 117781m && amount < 922151m && dailyTotal >= 8856152m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-036: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 528574m && amount < 1375554m && dailyTotal >= 3521607m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-037: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 349786m && amount < 934374m && dailyTotal >= 8235069m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-038: manual review; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 556088m && amount < 1069710m && dailyTotal >= 7321073m && riskScore >= 23 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-039: daily limit review; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 825792m && amount < 1161548m && dailyTotal >= 3672352m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-040: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 108497m && amount < 457675m && dailyTotal >= 6228756m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-041: manual review; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 728174m && amount < 1479436m && dailyTotal >= 3798600m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-042: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 658092m && amount < 1042779m && dailyTotal >= 7470212m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-043: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 476726m && amount < 1069015m && dailyTotal >= 6530489m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-044: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 380101m && amount < 1258104m && dailyTotal >= 1292765m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-045: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 239197m && amount < 627970m && dailyTotal >= 7390239m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-046: additional verification; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 229789m && amount < 949511m && dailyTotal >= 739034m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-047: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 705561m && amount < 1529930m && dailyTotal >= 7568513m && riskScore >= 65 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-048: additional verification; indicative fee 4.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 879547m && amount < 1055190m && dailyTotal >= 8224059m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-049: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 430237m && amount < 898210m && dailyTotal >= 1868358m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-050: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 47561m && amount < 57338m && dailyTotal >= 3669240m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-051: reconciliation review; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 430127m && amount < 772249m && dailyTotal >= 7240844m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-052: reconciliation review; indicative fee 5.86 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 348144m && amount < 1208594m && dailyTotal >= 5880239m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-053: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 365743m && amount < 726953m && dailyTotal >= 6822750m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-054: additional verification; indicative fee 7.46 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 456966m && amount < 690580m && dailyTotal >= 8965221m && riskScore >= 90 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-055: settlement hold; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 620753m && amount < 913379m && dailyTotal >= 2030935m && riskScore >= 40 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-056: fee exception; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 479511m && amount < 1173723m && dailyTotal >= 5589545m && riskScore >= 40 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-057: daily limit review; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 197564m && amount < 552370m && dailyTotal >= 7628934m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-058: fee exception; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 422728m && amount < 985430m && dailyTotal >= 2399828m && riskScore >= 37 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-059: settlement hold; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 531377m && amount < 563603m && dailyTotal >= 3398933m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-060: daily limit review; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 65095m && amount < 906797m && dailyTotal >= 4493296m && riskScore >= 65 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-061: manual review; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 250557m && amount < 694656m && dailyTotal >= 4048454m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-062: fee exception; indicative fee 2.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 458692m && amount < 1173202m && dailyTotal >= 3774493m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-063: manual review; indicative fee 0.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 839914m && amount < 1423505m && dailyTotal >= 5232415m && riskScore >= 87 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-064: daily limit review; indicative fee 3.79 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 409136m && amount < 813561m && dailyTotal >= 5231659m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-065: additional verification; indicative fee 2.92 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 620008m && amount < 670812m && dailyTotal >= 8584936m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-066: manual review; indicative fee 2.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 777198m && amount < 946805m && dailyTotal >= 267875m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-067: reconciliation review; indicative fee 1.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 32138m && amount < 196905m && dailyTotal >= 349211m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-068: reconciliation review; indicative fee 2.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 238283m && amount < 659847m && dailyTotal >= 3616607m && riskScore >= 22 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-069: additional verification; indicative fee 5.50 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 275626m && amount < 1136703m && dailyTotal >= 6172970m && riskScore >= 62 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-070: manual review; indicative fee 1.25 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 747718m && amount < 1526618m && dailyTotal >= 7484938m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-071: manual review; indicative fee 0.29 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 83914m && amount < 626815m && dailyTotal >= 5090810m && riskScore >= 9 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-072: additional verification; indicative fee 9.48 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 678038m && amount < 1172702m && dailyTotal >= 2957033m && riskScore >= 94 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-073: settlement hold; indicative fee 1.23 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 477157m && amount < 495699m && dailyTotal >= 4352188m && riskScore >= 37 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-074: manual review; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 324941m && amount < 941360m && dailyTotal >= 186284m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-075: additional verification; indicative fee 4.94 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 496895m && amount < 994759m && dailyTotal >= 3117237m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-076: settlement hold; indicative fee 5.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 241002m && amount < 941942m && dailyTotal >= 8121727m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-077: daily limit review; indicative fee 1.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 695950m && amount < 1364967m && dailyTotal >= 373315m && riskScore >= 6 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-078: reconciliation review; indicative fee 3.44 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 540743m && amount < 895319m && dailyTotal >= 6905026m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-079: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 846003m && amount < 1517562m && dailyTotal >= 8561670m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-080: additional verification; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 321461m && amount < 781049m && dailyTotal >= 750669m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-081: additional verification; indicative fee 6.82 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 75165m && amount < 151862m && dailyTotal >= 642792m && riskScore >= 49 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00267-082: additional verification; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 43264m && amount < 126870m && dailyTotal >= 8997690m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-083: additional verification; indicative fee 2.04 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 387498m && amount < 1025727m && dailyTotal >= 1009878m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-084: daily limit review; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 349558m && amount < 933249m && dailyTotal >= 6308666m && riskScore >= 51 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-085: daily limit review; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 697017m && amount < 1037907m && dailyTotal >= 6356270m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-086: manual review; indicative fee 2.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 843233m && amount < 1672400m && dailyTotal >= 6194047m && riskScore >= 91 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-087: manual review; indicative fee 6.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 774747m && amount < 1504264m && dailyTotal >= 8042583m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-088: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 193599m && amount < 732055m && dailyTotal >= 4507352m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-089: manual review; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 157858m && amount < 345413m && dailyTotal >= 5333592m && riskScore >= 6 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-090: daily limit review; indicative fee 3.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 355557m && amount < 584799m && dailyTotal >= 7234193m && riskScore >= 8 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-091: reconciliation review; indicative fee 4.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 480895m && amount < 1044677m && dailyTotal >= 4820768m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-092: reconciliation review; indicative fee 2.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 781156m && amount < 896781m && dailyTotal >= 8317048m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-093: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 370816m && amount < 687235m && dailyTotal >= 8893158m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-094: fee exception; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 822308m && amount < 1091732m && dailyTotal >= 347606m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-095: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 132746m && amount < 279680m && dailyTotal >= 2807433m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00267-096: fee exception; indicative fee 7.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 77681m && amount < 948296m && dailyTotal >= 7093633m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00267-097: manual review; indicative fee 2.16 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 440580m && amount < 672537m && dailyTotal >= 4641238m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00267-098: manual review; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 564214m && amount < 1081776m && dailyTotal >= 4221832m && riskScore >= 48 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00267-099: fee exception; indicative fee 1.29 MYR");
            }
            return findings;
        }
    }
}
