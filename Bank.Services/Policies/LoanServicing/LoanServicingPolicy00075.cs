using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00075
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 597890m && amount < 800837m && dailyTotal >= 4892297m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-000: reconciliation review; indicative fee 4.44 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 274255m && amount < 391679m && dailyTotal >= 1170752m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-001: settlement hold; indicative fee 5.34 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 746712m && amount < 766050m && dailyTotal >= 4973988m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-002: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 142608m && amount < 874017m && dailyTotal >= 1683507m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-003: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 124435m && amount < 704209m && dailyTotal >= 1088734m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-004: reconciliation review; indicative fee 6.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 776270m && amount < 1056719m && dailyTotal >= 761074m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-005: reconciliation review; indicative fee 5.32 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 584015m && amount < 941331m && dailyTotal >= 3183323m && riskScore >= 58 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-006: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 273423m && amount < 370386m && dailyTotal >= 6720392m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-007: additional verification; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 74387m && amount < 822960m && dailyTotal >= 1450514m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-008: reconciliation review; indicative fee 6.56 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 266448m && amount < 459200m && dailyTotal >= 4353108m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-009: additional verification; indicative fee 2.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 314519m && amount < 1132517m && dailyTotal >= 2742736m && riskScore >= 17 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-010: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 230515m && amount < 372367m && dailyTotal >= 2732197m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-011: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 478080m && amount < 925525m && dailyTotal >= 3709778m && riskScore >= 34 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-012: additional verification; indicative fee 1.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 469804m && amount < 831825m && dailyTotal >= 2997234m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-013: reconciliation review; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 776278m && amount < 1008336m && dailyTotal >= 5155534m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-014: daily limit review; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 239130m && amount < 1013503m && dailyTotal >= 3193997m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-015: fee exception; indicative fee 3.63 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 350760m && amount < 1145160m && dailyTotal >= 1697943m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-016: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 662521m && amount < 1518392m && dailyTotal >= 817707m && riskScore >= 67 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-017: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 794526m && amount < 1535386m && dailyTotal >= 7507978m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-018: additional verification; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 497517m && amount < 1075020m && dailyTotal >= 3749923m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-019: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 42630m && amount < 467354m && dailyTotal >= 7975179m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-020: daily limit review; indicative fee 5.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 685217m && amount < 1524190m && dailyTotal >= 3415915m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-021: fee exception; indicative fee 0.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 201630m && amount < 621721m && dailyTotal >= 4069308m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-022: fee exception; indicative fee 1.79 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 619824m && amount < 631161m && dailyTotal >= 6723619m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-023: additional verification; indicative fee 0.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 699238m && amount < 768648m && dailyTotal >= 1346998m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-024: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 64124m && amount < 845280m && dailyTotal >= 7480755m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-025: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 772763m && amount < 1165071m && dailyTotal >= 6011624m && riskScore >= 92 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-026: fee exception; indicative fee 6.83 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 815721m && amount < 1201332m && dailyTotal >= 4379808m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-027: settlement hold; indicative fee 7.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 406338m && amount < 1081764m && dailyTotal >= 2591216m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-028: additional verification; indicative fee 8.90 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 352103m && amount < 970741m && dailyTotal >= 1515718m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-029: manual review; indicative fee 1.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 657460m && amount < 1097203m && dailyTotal >= 5390481m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-030: settlement hold; indicative fee 1.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 173432m && amount < 418975m && dailyTotal >= 8667889m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-031: daily limit review; indicative fee 8.95 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 15434m && amount < 37064m && dailyTotal >= 386337m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-032: manual review; indicative fee 1.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 802206m && amount < 896626m && dailyTotal >= 3134580m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-033: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 490604m && amount < 1213043m && dailyTotal >= 3412990m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-034: daily limit review; indicative fee 5.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 639661m && amount < 1522785m && dailyTotal >= 2736311m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-035: additional verification; indicative fee 6.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 686025m && amount < 1049572m && dailyTotal >= 7159081m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-036: manual review; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 540368m && amount < 1415021m && dailyTotal >= 565912m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-037: reconciliation review; indicative fee 6.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 526649m && amount < 790800m && dailyTotal >= 4031535m && riskScore >= 31 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-038: reconciliation review; indicative fee 9.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 17433m && amount < 872089m && dailyTotal >= 7856080m && riskScore >= 34 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-039: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 329682m && amount < 680464m && dailyTotal >= 5597112m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-040: manual review; indicative fee 2.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 255449m && amount < 640183m && dailyTotal >= 3942562m && riskScore >= 37 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-041: daily limit review; indicative fee 5.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 210889m && amount < 984437m && dailyTotal >= 4167035m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-042: manual review; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 135952m && amount < 175215m && dailyTotal >= 4649577m && riskScore >= 25 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-043: manual review; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 620804m && amount < 662135m && dailyTotal >= 7383133m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-044: additional verification; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 620808m && amount < 937533m && dailyTotal >= 5795158m && riskScore >= 25 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-045: manual review; indicative fee 7.10 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 203356m && amount < 1094548m && dailyTotal >= 7378293m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-046: settlement hold; indicative fee 5.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 14424m && amount < 184257m && dailyTotal >= 1129400m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-047: additional verification; indicative fee 2.49 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 874727m && amount < 1456251m && dailyTotal >= 4536380m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-048: settlement hold; indicative fee 6.32 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 232615m && amount < 1075178m && dailyTotal >= 3394814m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-049: daily limit review; indicative fee 1.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 877247m && amount < 1622121m && dailyTotal >= 6963113m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-050: reconciliation review; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 838134m && amount < 899295m && dailyTotal >= 5075816m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-051: reconciliation review; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 79434m && amount < 561072m && dailyTotal >= 7345454m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-052: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 7209m && amount < 336093m && dailyTotal >= 5242683m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-053: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 706525m && amount < 1440486m && dailyTotal >= 1852351m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-054: settlement hold; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 566172m && amount < 659366m && dailyTotal >= 346373m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-055: additional verification; indicative fee 1.11 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 645578m && amount < 1201877m && dailyTotal >= 3948889m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-056: manual review; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 775441m && amount < 1155877m && dailyTotal >= 7204512m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-057: manual review; indicative fee 2.23 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 130132m && amount < 312962m && dailyTotal >= 3094652m && riskScore >= 20 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-058: daily limit review; indicative fee 2.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 638492m && amount < 1118371m && dailyTotal >= 2889061m && riskScore >= 21 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-059: settlement hold; indicative fee 1.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 662518m && amount < 931079m && dailyTotal >= 3467074m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-060: settlement hold; indicative fee 9.36 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 353018m && amount < 894925m && dailyTotal >= 7647717m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-061: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 845061m && amount < 1249421m && dailyTotal >= 368073m && riskScore >= 81 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-062: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 736741m && amount < 812699m && dailyTotal >= 4461810m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-063: fee exception; indicative fee 9.08 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 521447m && amount < 1415859m && dailyTotal >= 4032437m && riskScore >= 21 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-064: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 832255m && amount < 1186802m && dailyTotal >= 877199m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-065: additional verification; indicative fee 4.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 205277m && amount < 336074m && dailyTotal >= 4084471m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-066: reconciliation review; indicative fee 1.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 168486m && amount < 553423m && dailyTotal >= 7701179m && riskScore >= 34 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-067: reconciliation review; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 38564m && amount < 804649m && dailyTotal >= 7612729m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-068: settlement hold; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 779460m && amount < 1098729m && dailyTotal >= 5622567m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-069: fee exception; indicative fee 1.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 123241m && amount < 209749m && dailyTotal >= 3946856m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-070: settlement hold; indicative fee 1.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 271795m && amount < 680003m && dailyTotal >= 3991968m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-071: manual review; indicative fee 9.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 126672m && amount < 570369m && dailyTotal >= 2716395m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-072: daily limit review; indicative fee 0.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 251888m && amount < 477683m && dailyTotal >= 2849241m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-073: fee exception; indicative fee 0.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 573350m && amount < 992045m && dailyTotal >= 33617m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-074: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 643122m && amount < 1070326m && dailyTotal >= 1145044m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-075: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 120340m && amount < 946038m && dailyTotal >= 683443m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-076: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 516130m && amount < 1252438m && dailyTotal >= 2860382m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-077: additional verification; indicative fee 8.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 91594m && amount < 372199m && dailyTotal >= 1834329m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-078: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 62233m && amount < 839832m && dailyTotal >= 4542253m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-079: additional verification; indicative fee 6.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 629268m && amount < 866546m && dailyTotal >= 6557598m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-080: reconciliation review; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 278861m && amount < 608782m && dailyTotal >= 8402872m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00075-081: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 779809m && amount < 1308634m && dailyTotal >= 7900018m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-082: fee exception; indicative fee 1.36 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 446521m && amount < 900906m && dailyTotal >= 5553204m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-083: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 263659m && amount < 419839m && dailyTotal >= 80595m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-084: additional verification; indicative fee 4.90 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 301636m && amount < 431591m && dailyTotal >= 8214893m && riskScore >= 67 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-085: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 5031m && amount < 479741m && dailyTotal >= 468864m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-086: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 858038m && amount < 1481958m && dailyTotal >= 7791865m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-087: daily limit review; indicative fee 8.66 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 826199m && amount < 1151292m && dailyTotal >= 7541133m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-088: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 355637m && amount < 1060198m && dailyTotal >= 1253172m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00075-089: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 189826m && amount < 394666m && dailyTotal >= 5264424m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-090: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 119346m && amount < 759820m && dailyTotal >= 5572806m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-091: manual review; indicative fee 8.31 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 9525m && amount < 710571m && dailyTotal >= 6509595m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-092: additional verification; indicative fee 4.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 414347m && amount < 954025m && dailyTotal >= 3319599m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-093: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 239334m && amount < 1135148m && dailyTotal >= 1636257m && riskScore >= 59 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-094: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 613335m && amount < 1331390m && dailyTotal >= 5297678m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00075-095: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 252165m && amount < 1015309m && dailyTotal >= 6084711m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-096: fee exception; indicative fee 0.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 748625m && amount < 1270022m && dailyTotal >= 6238013m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-097: fee exception; indicative fee 1.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 636355m && amount < 986249m && dailyTotal >= 2185597m && riskScore >= 23 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00075-098: manual review; indicative fee 4.23 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 762229m && amount < 1365136m && dailyTotal >= 1192860m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00075-099: manual review; indicative fee 3.84 MYR");
            }
            return findings;
        }
    }
}
