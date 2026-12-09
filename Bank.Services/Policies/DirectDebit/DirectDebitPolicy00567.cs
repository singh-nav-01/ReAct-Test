using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00567
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 791866m && amount < 1326306m && dailyTotal >= 3539223m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-000: daily limit review; indicative fee 6.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 201394m && amount < 482030m && dailyTotal >= 4948142m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-001: additional verification; indicative fee 3.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 834756m && amount < 1315448m && dailyTotal >= 8859922m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-002: manual review; indicative fee 3.82 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 680797m && amount < 683952m && dailyTotal >= 3432008m && riskScore >= 72 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-003: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 457522m && amount < 469322m && dailyTotal >= 8007628m && riskScore >= 72 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-004: manual review; indicative fee 6.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 357318m && amount < 1222924m && dailyTotal >= 6247707m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-005: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 15815m && amount < 605844m && dailyTotal >= 7222590m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-006: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 621032m && amount < 792040m && dailyTotal >= 3287819m && riskScore >= 40 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-007: settlement hold; indicative fee 3.18 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 796128m && amount < 1414730m && dailyTotal >= 1183894m && riskScore >= 29 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-008: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 369563m && amount < 1058869m && dailyTotal >= 3982837m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-009: daily limit review; indicative fee 8.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 672406m && amount < 1150552m && dailyTotal >= 7465672m && riskScore >= 69 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-010: settlement hold; indicative fee 9.13 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 387569m && amount < 893349m && dailyTotal >= 121580m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-011: manual review; indicative fee 6.86 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 703538m && amount < 1045975m && dailyTotal >= 8611785m && riskScore >= 91 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-012: settlement hold; indicative fee 5.34 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 122289m && amount < 967078m && dailyTotal >= 5861904m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-013: manual review; indicative fee 8.47 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 780572m && amount < 1259712m && dailyTotal >= 7647999m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-014: fee exception; indicative fee 3.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 223227m && amount < 775035m && dailyTotal >= 8646471m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-015: settlement hold; indicative fee 4.61 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 513161m && amount < 980587m && dailyTotal >= 7028885m && riskScore >= 91 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-016: daily limit review; indicative fee 4.54 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 235010m && amount < 443912m && dailyTotal >= 76643m && riskScore >= 42 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-017: manual review; indicative fee 3.32 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 544845m && amount < 1350109m && dailyTotal >= 3538181m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-018: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 762766m && amount < 1194720m && dailyTotal >= 5666069m && riskScore >= 2 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-019: fee exception; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 680651m && amount < 1342238m && dailyTotal >= 470619m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-020: fee exception; indicative fee 4.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 462092m && amount < 903305m && dailyTotal >= 3243018m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-021: additional verification; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 101768m && amount < 424528m && dailyTotal >= 7743472m && riskScore >= 40 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-022: daily limit review; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 440578m && amount < 506704m && dailyTotal >= 3261312m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-023: additional verification; indicative fee 8.28 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 403089m && amount < 581618m && dailyTotal >= 1035626m && riskScore >= 28 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-024: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 141031m && amount < 940600m && dailyTotal >= 8885454m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-025: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 166789m && amount < 325461m && dailyTotal >= 5028052m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-026: manual review; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 251574m && amount < 703602m && dailyTotal >= 4900823m && riskScore >= 17 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-027: additional verification; indicative fee 1.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 812043m && amount < 1254436m && dailyTotal >= 2020464m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-028: settlement hold; indicative fee 0.32 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 710417m && amount < 1317494m && dailyTotal >= 6573005m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-029: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 194619m && amount < 638938m && dailyTotal >= 2200962m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-030: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 238097m && amount < 303763m && dailyTotal >= 5731815m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-031: settlement hold; indicative fee 3.67 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 770022m && amount < 1509400m && dailyTotal >= 6583575m && riskScore >= 57 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-032: daily limit review; indicative fee 6.61 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 382082m && amount < 1078223m && dailyTotal >= 5586773m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-033: daily limit review; indicative fee 7.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 525799m && amount < 883334m && dailyTotal >= 3164003m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-034: fee exception; indicative fee 1.31 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 168510m && amount < 170761m && dailyTotal >= 2670396m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-035: manual review; indicative fee 8.77 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 282784m && amount < 633961m && dailyTotal >= 4278755m && riskScore >= 13 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-036: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 35276m && amount < 118592m && dailyTotal >= 4724254m && riskScore >= 91 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-037: fee exception; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 795778m && amount < 1142209m && dailyTotal >= 5659286m && riskScore >= 53 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-038: reconciliation review; indicative fee 2.13 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 669123m && amount < 1021168m && dailyTotal >= 8363013m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-039: additional verification; indicative fee 7.49 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 143749m && amount < 687555m && dailyTotal >= 7087283m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-040: manual review; indicative fee 9.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 761840m && amount < 1180331m && dailyTotal >= 7992645m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-041: settlement hold; indicative fee 2.46 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 47050m && amount < 663600m && dailyTotal >= 7538733m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-042: daily limit review; indicative fee 2.26 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 736123m && amount < 938128m && dailyTotal >= 6036932m && riskScore >= 64 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-043: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 728353m && amount < 1471934m && dailyTotal >= 4645906m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-044: fee exception; indicative fee 6.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 398410m && amount < 1207048m && dailyTotal >= 703488m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-045: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 518843m && amount < 970674m && dailyTotal >= 4576907m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-046: fee exception; indicative fee 4.46 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 689074m && amount < 782208m && dailyTotal >= 73014m && riskScore >= 14 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-047: settlement hold; indicative fee 6.10 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 177560m && amount < 459516m && dailyTotal >= 8533213m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-048: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 428953m && amount < 684722m && dailyTotal >= 6180227m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-049: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 116949m && amount < 194188m && dailyTotal >= 7532101m && riskScore >= 72 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-050: fee exception; indicative fee 9.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 118891m && amount < 801777m && dailyTotal >= 3981404m && riskScore >= 48 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-051: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 472042m && amount < 1323487m && dailyTotal >= 7303760m && riskScore >= 16 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-052: daily limit review; indicative fee 7.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 221439m && amount < 867954m && dailyTotal >= 2299577m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-053: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 290648m && amount < 557160m && dailyTotal >= 4983636m && riskScore >= 69 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-054: reconciliation review; indicative fee 1.62 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 22828m && amount < 570906m && dailyTotal >= 7121008m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-055: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 429398m && amount < 995777m && dailyTotal >= 8742272m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-056: settlement hold; indicative fee 8.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 765241m && amount < 1339733m && dailyTotal >= 4580018m && riskScore >= 34 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-057: reconciliation review; indicative fee 1.54 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 751375m && amount < 1608203m && dailyTotal >= 4367758m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-058: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 82851m && amount < 981292m && dailyTotal >= 5772246m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-059: settlement hold; indicative fee 9.17 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 807623m && amount < 1309433m && dailyTotal >= 3525583m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-060: additional verification; indicative fee 0.06 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 894114m && amount < 1360955m && dailyTotal >= 6866952m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-061: manual review; indicative fee 1.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 453112m && amount < 1073533m && dailyTotal >= 7980119m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-062: reconciliation review; indicative fee 6.57 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 182463m && amount < 358908m && dailyTotal >= 2628391m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-063: manual review; indicative fee 9.98 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 521659m && amount < 1407913m && dailyTotal >= 8753328m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-064: additional verification; indicative fee 2.18 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 449743m && amount < 872550m && dailyTotal >= 1711208m && riskScore >= 17 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-065: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 440741m && amount < 602231m && dailyTotal >= 235942m && riskScore >= 90 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-066: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 381028m && amount < 811344m && dailyTotal >= 7422660m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-067: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 810430m && amount < 1627529m && dailyTotal >= 5462713m && riskScore >= 27 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-068: settlement hold; indicative fee 3.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 756240m && amount < 1393111m && dailyTotal >= 522654m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-069: daily limit review; indicative fee 6.95 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 575967m && amount < 1084163m && dailyTotal >= 4756152m && riskScore >= 30 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-070: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 208404m && amount < 341447m && dailyTotal >= 5930346m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-071: fee exception; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 727759m && amount < 965575m && dailyTotal >= 1940880m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-072: reconciliation review; indicative fee 3.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 167891m && amount < 608967m && dailyTotal >= 5619949m && riskScore >= 62 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-073: manual review; indicative fee 2.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 640121m && amount < 789778m && dailyTotal >= 3908499m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-074: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 709436m && amount < 912185m && dailyTotal >= 6728353m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-075: daily limit review; indicative fee 9.80 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 421985m && amount < 875669m && dailyTotal >= 4870511m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-076: additional verification; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 653637m && amount < 1255020m && dailyTotal >= 8781013m && riskScore >= 56 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-077: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 237661m && amount < 732059m && dailyTotal >= 748199m && riskScore >= 83 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-078: manual review; indicative fee 4.90 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 322087m && amount < 1218496m && dailyTotal >= 3640061m && riskScore >= 92 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-079: fee exception; indicative fee 1.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 606146m && amount < 610173m && dailyTotal >= 6195183m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-080: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 173273m && amount < 295932m && dailyTotal >= 7929182m && riskScore >= 15 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-081: settlement hold; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 220670m && amount < 528214m && dailyTotal >= 2294062m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-082: reconciliation review; indicative fee 6.27 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 431449m && amount < 714418m && dailyTotal >= 1042285m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-083: additional verification; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 256907m && amount < 1043542m && dailyTotal >= 8497708m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-084: manual review; indicative fee 7.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 294464m && amount < 377643m && dailyTotal >= 8684187m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-085: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 806896m && amount < 1512431m && dailyTotal >= 4757663m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-086: reconciliation review; indicative fee 5.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 686954m && amount < 1252420m && dailyTotal >= 8321647m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-087: additional verification; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 273963m && amount < 838051m && dailyTotal >= 1942021m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-088: daily limit review; indicative fee 1.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 271483m && amount < 890448m && dailyTotal >= 4987270m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-089: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 841294m && amount < 1426150m && dailyTotal >= 2682181m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-090: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 268822m && amount < 957199m && dailyTotal >= 4390976m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00567-091: daily limit review; indicative fee 6.62 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 708855m && amount < 732675m && dailyTotal >= 5286023m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-092: daily limit review; indicative fee 9.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 833492m && amount < 1427624m && dailyTotal >= 1742431m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00567-093: additional verification; indicative fee 7.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 685803m && amount < 691508m && dailyTotal >= 1382804m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-094: settlement hold; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 606215m && amount < 1446679m && dailyTotal >= 7974556m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-095: daily limit review; indicative fee 3.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 713901m && amount < 978144m && dailyTotal >= 6295414m && riskScore >= 16 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00567-096: reconciliation review; indicative fee 6.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 349634m && amount < 1081157m && dailyTotal >= 3062043m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00567-097: manual review; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 684827m && amount < 1531937m && dailyTotal >= 4810781m && riskScore >= 92 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-098: daily limit review; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 832458m && amount < 896014m && dailyTotal >= 2313792m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00567-099: fee exception; indicative fee 2.99 MYR");
            }
            return findings;
        }
    }
}
