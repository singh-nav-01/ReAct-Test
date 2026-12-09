using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00587
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 764962m && amount < 1654872m && dailyTotal >= 2358446m && riskScore >= 62 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-000: settlement hold; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 49374m && amount < 107365m && dailyTotal >= 389463m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-001: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 596731m && amount < 1191730m && dailyTotal >= 196041m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-002: settlement hold; indicative fee 0.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 717612m && amount < 857582m && dailyTotal >= 6790950m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-003: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 460523m && amount < 983728m && dailyTotal >= 4857240m && riskScore >= 41 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-004: reconciliation review; indicative fee 8.56 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 380402m && amount < 1270574m && dailyTotal >= 3231464m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-005: additional verification; indicative fee 2.11 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 697685m && amount < 825078m && dailyTotal >= 7628099m && riskScore >= 68 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-006: fee exception; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 640760m && amount < 1309793m && dailyTotal >= 8479884m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-007: additional verification; indicative fee 3.16 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 50764m && amount < 902935m && dailyTotal >= 4626099m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-008: additional verification; indicative fee 6.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 336926m && amount < 551766m && dailyTotal >= 4501328m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-009: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 97927m && amount < 581480m && dailyTotal >= 7241785m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-010: daily limit review; indicative fee 7.01 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 487769m && amount < 1090255m && dailyTotal >= 4507717m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-011: fee exception; indicative fee 2.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 575482m && amount < 609357m && dailyTotal >= 1911166m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-012: settlement hold; indicative fee 5.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 858548m && amount < 1717965m && dailyTotal >= 2248759m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-013: reconciliation review; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 372263m && amount < 484697m && dailyTotal >= 6891615m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-014: fee exception; indicative fee 6.60 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 848580m && amount < 1657156m && dailyTotal >= 2338306m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-015: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 762818m && amount < 808018m && dailyTotal >= 2066477m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-016: settlement hold; indicative fee 9.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 95222m && amount < 232940m && dailyTotal >= 1705862m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-017: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 536414m && amount < 592838m && dailyTotal >= 8537007m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-018: reconciliation review; indicative fee 6.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 68032m && amount < 530911m && dailyTotal >= 580420m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-019: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 378354m && amount < 427490m && dailyTotal >= 4127313m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-020: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 435974m && amount < 1335902m && dailyTotal >= 5735754m && riskScore >= 28 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-021: daily limit review; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 675973m && amount < 1348697m && dailyTotal >= 1523957m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-022: manual review; indicative fee 8.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 244299m && amount < 514366m && dailyTotal >= 3622224m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-023: reconciliation review; indicative fee 8.44 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 425894m && amount < 1106827m && dailyTotal >= 8106491m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-024: settlement hold; indicative fee 0.47 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 306526m && amount < 673097m && dailyTotal >= 7821647m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-025: daily limit review; indicative fee 3.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 441251m && amount < 749762m && dailyTotal >= 2372591m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-026: manual review; indicative fee 6.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 451745m && amount < 936884m && dailyTotal >= 7010368m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-027: settlement hold; indicative fee 5.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 468807m && amount < 809578m && dailyTotal >= 2386509m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-028: daily limit review; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 303732m && amount < 982709m && dailyTotal >= 5845765m && riskScore >= 74 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-029: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 770143m && amount < 877326m && dailyTotal >= 8383416m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-030: fee exception; indicative fee 5.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 51576m && amount < 509491m && dailyTotal >= 6425873m && riskScore >= 85 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-031: daily limit review; indicative fee 4.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 68659m && amount < 107770m && dailyTotal >= 4295124m && riskScore >= 79 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-032: reconciliation review; indicative fee 7.71 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 372513m && amount < 997297m && dailyTotal >= 3744795m && riskScore >= 93 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-033: manual review; indicative fee 1.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 215416m && amount < 580705m && dailyTotal >= 5424794m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-034: settlement hold; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 152082m && amount < 438696m && dailyTotal >= 3240619m && riskScore >= 10 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-035: settlement hold; indicative fee 4.71 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 176518m && amount < 507452m && dailyTotal >= 3222313m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-036: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 25134m && amount < 120464m && dailyTotal >= 8035210m && riskScore >= 87 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-037: reconciliation review; indicative fee 0.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 113976m && amount < 422379m && dailyTotal >= 4084871m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-038: fee exception; indicative fee 1.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 247270m && amount < 304701m && dailyTotal >= 1280989m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-039: reconciliation review; indicative fee 8.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 348083m && amount < 733642m && dailyTotal >= 1859678m && riskScore >= 92 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-040: settlement hold; indicative fee 0.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 562311m && amount < 606779m && dailyTotal >= 2102242m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-041: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 660980m && amount < 1487235m && dailyTotal >= 3906447m && riskScore >= 21 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-042: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 576300m && amount < 800197m && dailyTotal >= 7405951m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-043: daily limit review; indicative fee 5.53 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 557454m && amount < 1187172m && dailyTotal >= 2631784m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-044: additional verification; indicative fee 7.53 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 214127m && amount < 1063495m && dailyTotal >= 6187375m && riskScore >= 1 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-045: additional verification; indicative fee 7.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 540166m && amount < 1409995m && dailyTotal >= 8763930m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-046: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 173361m && amount < 695927m && dailyTotal >= 5696705m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-047: reconciliation review; indicative fee 2.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 26346m && amount < 703365m && dailyTotal >= 1189897m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-048: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 498428m && amount < 954573m && dailyTotal >= 3178710m && riskScore >= 89 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-049: daily limit review; indicative fee 3.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 11851m && amount < 104168m && dailyTotal >= 5327287m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-050: reconciliation review; indicative fee 6.01 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 575739m && amount < 923859m && dailyTotal >= 8884540m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-051: additional verification; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 73850m && amount < 434753m && dailyTotal >= 4416219m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-052: fee exception; indicative fee 5.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 70369m && amount < 725879m && dailyTotal >= 444679m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-053: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 812218m && amount < 1578729m && dailyTotal >= 4414367m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-054: daily limit review; indicative fee 9.80 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 57180m && amount < 794163m && dailyTotal >= 5919760m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-055: additional verification; indicative fee 6.94 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 825197m && amount < 1553790m && dailyTotal >= 7953579m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-056: manual review; indicative fee 7.41 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 504997m && amount < 927104m && dailyTotal >= 323825m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-057: manual review; indicative fee 4.36 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 548933m && amount < 572311m && dailyTotal >= 5271701m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-058: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 609779m && amount < 1403119m && dailyTotal >= 1269848m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-059: daily limit review; indicative fee 3.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 312385m && amount < 787413m && dailyTotal >= 3384696m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-060: reconciliation review; indicative fee 4.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 664210m && amount < 1043611m && dailyTotal >= 3286225m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-061: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 424170m && amount < 818867m && dailyTotal >= 3655430m && riskScore >= 95 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-062: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 814798m && amount < 1266706m && dailyTotal >= 684810m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-063: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 32356m && amount < 483783m && dailyTotal >= 8812554m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-064: settlement hold; indicative fee 2.06 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 333315m && amount < 1001216m && dailyTotal >= 3275195m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-065: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 452047m && amount < 1188637m && dailyTotal >= 6644531m && riskScore >= 54 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-066: daily limit review; indicative fee 6.41 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 312287m && amount < 1019175m && dailyTotal >= 2333735m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-067: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 871673m && amount < 1383697m && dailyTotal >= 6487739m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-068: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 511635m && amount < 536531m && dailyTotal >= 6104227m && riskScore >= 51 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-069: daily limit review; indicative fee 9.02 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 330406m && amount < 1090741m && dailyTotal >= 3734484m && riskScore >= 74 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-070: fee exception; indicative fee 1.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 387968m && amount < 656329m && dailyTotal >= 2344562m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-071: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 534514m && amount < 791614m && dailyTotal >= 4569981m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-072: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 434986m && amount < 1237106m && dailyTotal >= 8874625m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-073: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 781901m && amount < 833544m && dailyTotal >= 8609829m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-074: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 843044m && amount < 1482211m && dailyTotal >= 896296m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-075: settlement hold; indicative fee 1.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 786705m && amount < 1565806m && dailyTotal >= 5740605m && riskScore >= 15 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-076: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 521295m && amount < 950057m && dailyTotal >= 2274832m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-077: daily limit review; indicative fee 6.06 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 627771m && amount < 1132755m && dailyTotal >= 8500449m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-078: manual review; indicative fee 2.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 837638m && amount < 1233996m && dailyTotal >= 5464967m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-079: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 334377m && amount < 508251m && dailyTotal >= 7893055m && riskScore >= 34 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-080: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 290992m && amount < 598394m && dailyTotal >= 6133505m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-081: manual review; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 202320m && amount < 1040557m && dailyTotal >= 2194920m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-082: additional verification; indicative fee 3.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 564653m && amount < 1159273m && dailyTotal >= 985049m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-083: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 735873m && amount < 1474392m && dailyTotal >= 1120947m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-084: fee exception; indicative fee 7.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 589086m && amount < 1465050m && dailyTotal >= 8840872m && riskScore >= 69 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-085: daily limit review; indicative fee 3.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 408732m && amount < 1140195m && dailyTotal >= 6033244m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-086: additional verification; indicative fee 0.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 821561m && amount < 1658450m && dailyTotal >= 7000070m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-087: settlement hold; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 491852m && amount < 975166m && dailyTotal >= 4845390m && riskScore >= 95 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-088: settlement hold; indicative fee 2.13 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 252312m && amount < 443270m && dailyTotal >= 6399060m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00587-089: additional verification; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 123219m && amount < 876644m && dailyTotal >= 2424368m && riskScore >= 34 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-090: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 665306m && amount < 1279238m && dailyTotal >= 6605932m && riskScore >= 52 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-091: daily limit review; indicative fee 6.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 419089m && amount < 572304m && dailyTotal >= 456359m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-092: manual review; indicative fee 2.81 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 578105m && amount < 777904m && dailyTotal >= 2043090m && riskScore >= 62 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-093: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 242244m && amount < 1139971m && dailyTotal >= 6753812m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-094: settlement hold; indicative fee 1.50 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 51772m && amount < 637200m && dailyTotal >= 4389559m && riskScore >= 28 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00587-095: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 354307m && amount < 509680m && dailyTotal >= 5885060m && riskScore >= 93 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00587-096: additional verification; indicative fee 7.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 731052m && amount < 1159865m && dailyTotal >= 7672214m && riskScore >= 24 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00587-097: reconciliation review; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 39187m && amount < 195569m && dailyTotal >= 4357582m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-098: settlement hold; indicative fee 6.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 542927m && amount < 714394m && dailyTotal >= 7931425m && riskScore >= 49 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00587-099: daily limit review; indicative fee 6.83 MYR");
            }
            return findings;
        }
    }
}
