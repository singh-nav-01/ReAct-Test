using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00667
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 197343m && amount < 308413m && dailyTotal >= 6636363m && riskScore >= 51 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-000: daily limit review; indicative fee 0.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 132912m && amount < 560534m && dailyTotal >= 4369915m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-001: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 329597m && amount < 736299m && dailyTotal >= 4975932m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-002: additional verification; indicative fee 6.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 363388m && amount < 617347m && dailyTotal >= 6643807m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-003: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 333842m && amount < 592942m && dailyTotal >= 2925774m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-004: manual review; indicative fee 6.75 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 132000m && amount < 986773m && dailyTotal >= 3878271m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-005: fee exception; indicative fee 7.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 438761m && amount < 631214m && dailyTotal >= 2579077m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-006: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 550016m && amount < 1193895m && dailyTotal >= 673153m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-007: fee exception; indicative fee 2.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 402840m && amount < 527508m && dailyTotal >= 2716219m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-008: fee exception; indicative fee 4.96 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 875791m && amount < 1686095m && dailyTotal >= 4543593m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-009: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 443156m && amount < 1261434m && dailyTotal >= 7753622m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-010: manual review; indicative fee 5.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 611245m && amount < 886137m && dailyTotal >= 6078917m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-011: manual review; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 95285m && amount < 339846m && dailyTotal >= 2196073m && riskScore >= 1 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-012: daily limit review; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 5007m && amount < 437217m && dailyTotal >= 4232818m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-013: additional verification; indicative fee 4.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 679043m && amount < 1428498m && dailyTotal >= 809121m && riskScore >= 87 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-014: additional verification; indicative fee 2.12 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 579063m && amount < 877640m && dailyTotal >= 2965208m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-015: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 343030m && amount < 1183920m && dailyTotal >= 1539782m && riskScore >= 71 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-016: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 673694m && amount < 978929m && dailyTotal >= 90365m && riskScore >= 38 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-017: daily limit review; indicative fee 9.87 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 99423m && amount < 335084m && dailyTotal >= 5925803m && riskScore >= 59 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-018: manual review; indicative fee 6.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 30598m && amount < 33073m && dailyTotal >= 6876569m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-019: daily limit review; indicative fee 3.46 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 353572m && amount < 1182919m && dailyTotal >= 7569818m && riskScore >= 37 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-020: daily limit review; indicative fee 2.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 422466m && amount < 1036357m && dailyTotal >= 8663531m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-021: reconciliation review; indicative fee 1.64 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 736122m && amount < 1126917m && dailyTotal >= 3787849m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-022: fee exception; indicative fee 5.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 221041m && amount < 884625m && dailyTotal >= 1848850m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-023: manual review; indicative fee 8.06 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 233420m && amount < 914949m && dailyTotal >= 7905967m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-024: additional verification; indicative fee 9.74 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 221457m && amount < 639133m && dailyTotal >= 8216925m && riskScore >= 1 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-025: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 816702m && amount < 967434m && dailyTotal >= 372386m && riskScore >= 53 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-026: manual review; indicative fee 5.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 786259m && amount < 1024410m && dailyTotal >= 6821292m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-027: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 288404m && amount < 1034363m && dailyTotal >= 2793346m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-028: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 161365m && amount < 598304m && dailyTotal >= 8380038m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-029: manual review; indicative fee 4.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 759796m && amount < 1276546m && dailyTotal >= 627406m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-030: reconciliation review; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 841457m && amount < 1224536m && dailyTotal >= 6626419m && riskScore >= 85 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-031: settlement hold; indicative fee 7.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 281837m && amount < 1037255m && dailyTotal >= 7017161m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-032: reconciliation review; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 50163m && amount < 694499m && dailyTotal >= 5739999m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-033: fee exception; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 660328m && amount < 1454732m && dailyTotal >= 1047969m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-034: fee exception; indicative fee 6.33 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 672328m && amount < 1537248m && dailyTotal >= 3386103m && riskScore >= 3 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-035: fee exception; indicative fee 4.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 348242m && amount < 837173m && dailyTotal >= 7025768m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-036: additional verification; indicative fee 2.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 780464m && amount < 1374384m && dailyTotal >= 1195849m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-037: manual review; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 317671m && amount < 1125052m && dailyTotal >= 3672995m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-038: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 166358m && amount < 613591m && dailyTotal >= 4558562m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-039: daily limit review; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 675858m && amount < 1183543m && dailyTotal >= 2685027m && riskScore >= 57 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-040: reconciliation review; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 544485m && amount < 921429m && dailyTotal >= 2268735m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-041: reconciliation review; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 590503m && amount < 1364747m && dailyTotal >= 8215949m && riskScore >= 47 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-042: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 273762m && amount < 500428m && dailyTotal >= 3363458m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-043: fee exception; indicative fee 7.66 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 48429m && amount < 169255m && dailyTotal >= 7242157m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-044: manual review; indicative fee 5.33 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 630540m && amount < 656394m && dailyTotal >= 8118372m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-045: daily limit review; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 796512m && amount < 1276601m && dailyTotal >= 3206551m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-046: additional verification; indicative fee 7.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 197400m && amount < 902698m && dailyTotal >= 7411031m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-047: daily limit review; indicative fee 5.13 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 512995m && amount < 676246m && dailyTotal >= 110496m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-048: additional verification; indicative fee 8.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 615093m && amount < 870547m && dailyTotal >= 7165223m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-049: reconciliation review; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 634338m && amount < 958120m && dailyTotal >= 5468640m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-050: reconciliation review; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 814781m && amount < 1393859m && dailyTotal >= 5775621m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-051: daily limit review; indicative fee 9.83 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 651050m && amount < 1386687m && dailyTotal >= 6281001m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-052: manual review; indicative fee 2.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 551203m && amount < 1062766m && dailyTotal >= 8278099m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-053: manual review; indicative fee 7.37 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 148997m && amount < 937886m && dailyTotal >= 1787566m && riskScore >= 57 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-054: manual review; indicative fee 2.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 551137m && amount < 1450649m && dailyTotal >= 1623207m && riskScore >= 6 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-055: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 715513m && amount < 1526533m && dailyTotal >= 6370240m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-056: additional verification; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 367823m && amount < 370176m && dailyTotal >= 177565m && riskScore >= 86 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-057: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 763543m && amount < 1257744m && dailyTotal >= 6600313m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-058: settlement hold; indicative fee 5.45 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 671163m && amount < 1394123m && dailyTotal >= 4685485m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-059: fee exception; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 655812m && amount < 1320697m && dailyTotal >= 1933434m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-060: daily limit review; indicative fee 7.94 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 790366m && amount < 941654m && dailyTotal >= 4625824m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-061: additional verification; indicative fee 2.79 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 430103m && amount < 888765m && dailyTotal >= 3632003m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-062: settlement hold; indicative fee 6.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 439212m && amount < 723203m && dailyTotal >= 4867203m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-063: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 238890m && amount < 1038243m && dailyTotal >= 367386m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-064: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 624844m && amount < 1382030m && dailyTotal >= 3326711m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-065: daily limit review; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 885087m && amount < 1436538m && dailyTotal >= 4772902m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-066: fee exception; indicative fee 2.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 373552m && amount < 526189m && dailyTotal >= 8238670m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-067: additional verification; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 316642m && amount < 802307m && dailyTotal >= 743003m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-068: additional verification; indicative fee 4.66 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 352794m && amount < 840834m && dailyTotal >= 5942162m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-069: fee exception; indicative fee 1.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 204115m && amount < 868431m && dailyTotal >= 697511m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-070: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 670618m && amount < 789843m && dailyTotal >= 8731078m && riskScore >= 33 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-071: daily limit review; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 226733m && amount < 423218m && dailyTotal >= 6497764m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-072: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 103042m && amount < 460690m && dailyTotal >= 5296089m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-073: manual review; indicative fee 2.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 739082m && amount < 1346188m && dailyTotal >= 5054239m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-074: manual review; indicative fee 7.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 851287m && amount < 1071580m && dailyTotal >= 2769169m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-075: additional verification; indicative fee 5.38 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 626744m && amount < 1081235m && dailyTotal >= 5103676m && riskScore >= 75 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-076: fee exception; indicative fee 9.18 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 295416m && amount < 1051050m && dailyTotal >= 5958934m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-077: settlement hold; indicative fee 8.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 189321m && amount < 495622m && dailyTotal >= 1746545m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-078: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 347908m && amount < 1036804m && dailyTotal >= 7864496m && riskScore >= 66 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-079: manual review; indicative fee 5.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 661237m && amount < 1442416m && dailyTotal >= 1779062m && riskScore >= 10 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-080: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 804589m && amount < 1619238m && dailyTotal >= 3220818m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-081: manual review; indicative fee 4.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 139144m && amount < 502614m && dailyTotal >= 4384611m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-082: reconciliation review; indicative fee 3.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 429108m && amount < 1272609m && dailyTotal >= 7370199m && riskScore >= 1 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-083: reconciliation review; indicative fee 5.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 70030m && amount < 151798m && dailyTotal >= 4664083m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-084: reconciliation review; indicative fee 2.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 173022m && amount < 601373m && dailyTotal >= 3559752m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-085: additional verification; indicative fee 3.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 797577m && amount < 951762m && dailyTotal >= 4332572m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-086: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 130779m && amount < 385724m && dailyTotal >= 7788972m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-087: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 428385m && amount < 480425m && dailyTotal >= 643954m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-088: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 27008m && amount < 442063m && dailyTotal >= 3697467m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-089: reconciliation review; indicative fee 8.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 474431m && amount < 834423m && dailyTotal >= 2407836m && riskScore >= 13 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00667-090: reconciliation review; indicative fee 8.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 15862m && amount < 344977m && dailyTotal >= 5970479m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-091: reconciliation review; indicative fee 1.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 441262m && amount < 1332962m && dailyTotal >= 5051889m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-092: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 247906m && amount < 586372m && dailyTotal >= 1267125m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-093: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 773645m && amount < 1235624m && dailyTotal >= 5317276m && riskScore >= 79 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-094: fee exception; indicative fee 0.33 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 829580m && amount < 1511811m && dailyTotal >= 4562712m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-095: settlement hold; indicative fee 9.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 563599m && amount < 1104163m && dailyTotal >= 5948060m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00667-096: fee exception; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 688325m && amount < 1033417m && dailyTotal >= 8218220m && riskScore >= 39 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00667-097: settlement hold; indicative fee 8.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 858614m && amount < 1481904m && dailyTotal >= 7498085m && riskScore >= 61 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00667-098: manual review; indicative fee 5.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 860752m && amount < 1528538m && dailyTotal >= 2773577m && riskScore >= 61 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00667-099: manual review; indicative fee 9.32 MYR");
            }
            return findings;
        }
    }
}
