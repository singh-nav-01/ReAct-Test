using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00158
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 261147m && amount < 938156m && dailyTotal >= 3566797m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-000: manual review; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 496233m && amount < 1395474m && dailyTotal >= 4894053m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-001: manual review; indicative fee 3.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 635514m && amount < 1269823m && dailyTotal >= 5470357m && riskScore >= 40 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-002: settlement hold; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 514472m && amount < 599353m && dailyTotal >= 255029m && riskScore >= 65 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-003: additional verification; indicative fee 3.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 371297m && amount < 598972m && dailyTotal >= 6927330m && riskScore >= 15 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-004: fee exception; indicative fee 3.83 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 263037m && amount < 1070654m && dailyTotal >= 3793745m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-005: settlement hold; indicative fee 0.32 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 303176m && amount < 885669m && dailyTotal >= 1171628m && riskScore >= 71 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-006: fee exception; indicative fee 2.22 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 310018m && amount < 893549m && dailyTotal >= 5657463m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-007: manual review; indicative fee 6.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 125595m && amount < 650343m && dailyTotal >= 4362735m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-008: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 472569m && amount < 1210328m && dailyTotal >= 5629571m && riskScore >= 92 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-009: additional verification; indicative fee 0.16 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 576503m && amount < 1263432m && dailyTotal >= 5429243m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-010: manual review; indicative fee 4.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 343167m && amount < 715471m && dailyTotal >= 8704635m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-011: daily limit review; indicative fee 5.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 896609m && amount < 1078593m && dailyTotal >= 5203561m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-012: additional verification; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 553477m && amount < 1323935m && dailyTotal >= 5656192m && riskScore >= 35 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-013: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 207257m && amount < 649022m && dailyTotal >= 2961113m && riskScore >= 25 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-014: fee exception; indicative fee 4.96 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 553101m && amount < 1099332m && dailyTotal >= 1264509m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-015: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 762200m && amount < 1241748m && dailyTotal >= 6693376m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-016: settlement hold; indicative fee 0.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 342606m && amount < 443434m && dailyTotal >= 8692609m && riskScore >= 98 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-017: daily limit review; indicative fee 9.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 461952m && amount < 1173481m && dailyTotal >= 6754177m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-018: settlement hold; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 235004m && amount < 282234m && dailyTotal >= 1546664m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-019: daily limit review; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 761324m && amount < 1422998m && dailyTotal >= 7151437m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-020: manual review; indicative fee 1.03 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 253589m && amount < 555621m && dailyTotal >= 4240165m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-021: settlement hold; indicative fee 9.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 12404m && amount < 115902m && dailyTotal >= 996957m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-022: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 270225m && amount < 672647m && dailyTotal >= 6705904m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-023: settlement hold; indicative fee 6.87 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 554902m && amount < 760463m && dailyTotal >= 4449863m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-024: daily limit review; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 698206m && amount < 873023m && dailyTotal >= 3114407m && riskScore >= 18 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-025: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 264172m && amount < 919233m && dailyTotal >= 1408982m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-026: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 298382m && amount < 331626m && dailyTotal >= 8699065m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-027: settlement hold; indicative fee 0.64 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 715606m && amount < 1405996m && dailyTotal >= 8138679m && riskScore >= 15 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-028: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 413954m && amount < 414432m && dailyTotal >= 2427859m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-029: settlement hold; indicative fee 4.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 578036m && amount < 807548m && dailyTotal >= 1694105m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-030: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 226836m && amount < 843989m && dailyTotal >= 326601m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-031: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 401042m && amount < 703420m && dailyTotal >= 45278m && riskScore >= 11 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-032: additional verification; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 802228m && amount < 1007498m && dailyTotal >= 8068070m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-033: reconciliation review; indicative fee 5.56 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 323819m && amount < 632216m && dailyTotal >= 3461791m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-034: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 733161m && amount < 1374355m && dailyTotal >= 8147560m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-035: settlement hold; indicative fee 7.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 65728m && amount < 912349m && dailyTotal >= 5521737m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-036: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 822976m && amount < 909010m && dailyTotal >= 4977213m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-037: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 756189m && amount < 1514754m && dailyTotal >= 623221m && riskScore >= 41 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-038: reconciliation review; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 262203m && amount < 783105m && dailyTotal >= 6085246m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-039: fee exception; indicative fee 4.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 504679m && amount < 577894m && dailyTotal >= 8119561m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-040: additional verification; indicative fee 5.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 57241m && amount < 751260m && dailyTotal >= 5598040m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-041: additional verification; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 670347m && amount < 1127222m && dailyTotal >= 5523059m && riskScore >= 25 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-042: fee exception; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 117083m && amount < 912376m && dailyTotal >= 5668232m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-043: additional verification; indicative fee 0.24 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 349649m && amount < 766816m && dailyTotal >= 5438462m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-044: settlement hold; indicative fee 9.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 390696m && amount < 515949m && dailyTotal >= 52822m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-045: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 572852m && amount < 1339128m && dailyTotal >= 5308274m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-046: additional verification; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 546997m && amount < 652798m && dailyTotal >= 1365880m && riskScore >= 24 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-047: fee exception; indicative fee 7.69 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 765958m && amount < 1621388m && dailyTotal >= 8948100m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-048: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 854559m && amount < 1685139m && dailyTotal >= 633838m && riskScore >= 49 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-049: manual review; indicative fee 7.28 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 7160m && amount < 796160m && dailyTotal >= 2138950m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-050: additional verification; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 531241m && amount < 769274m && dailyTotal >= 8712534m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-051: additional verification; indicative fee 0.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 64118m && amount < 933979m && dailyTotal >= 2888621m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-052: fee exception; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 748941m && amount < 1277147m && dailyTotal >= 892099m && riskScore >= 7 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-053: daily limit review; indicative fee 4.82 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 104210m && amount < 341575m && dailyTotal >= 5691333m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-054: manual review; indicative fee 4.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 219787m && amount < 1072149m && dailyTotal >= 7296691m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-055: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 158250m && amount < 911320m && dailyTotal >= 235245m && riskScore >= 4 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-056: manual review; indicative fee 8.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 251197m && amount < 291172m && dailyTotal >= 7215766m && riskScore >= 19 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-057: manual review; indicative fee 5.63 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 291607m && amount < 583427m && dailyTotal >= 8051538m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-058: daily limit review; indicative fee 5.18 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 510140m && amount < 745513m && dailyTotal >= 8396207m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-059: settlement hold; indicative fee 5.56 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 259447m && amount < 787021m && dailyTotal >= 4365579m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-060: settlement hold; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 848822m && amount < 1688200m && dailyTotal >= 2344042m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-061: additional verification; indicative fee 2.61 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 247081m && amount < 1013156m && dailyTotal >= 941573m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-062: fee exception; indicative fee 2.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 122327m && amount < 339850m && dailyTotal >= 504207m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-063: fee exception; indicative fee 4.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 255212m && amount < 1094688m && dailyTotal >= 6224277m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-064: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 448354m && amount < 994715m && dailyTotal >= 8405205m && riskScore >= 99 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-065: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 573683m && amount < 635822m && dailyTotal >= 3805862m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-066: settlement hold; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 833012m && amount < 1686479m && dailyTotal >= 8753190m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-067: settlement hold; indicative fee 9.49 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 561431m && amount < 1165712m && dailyTotal >= 4245023m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-068: manual review; indicative fee 5.12 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 263349m && amount < 799563m && dailyTotal >= 2231143m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-069: daily limit review; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 759875m && amount < 909548m && dailyTotal >= 4091414m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-070: daily limit review; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 94674m && amount < 611996m && dailyTotal >= 468398m && riskScore >= 15 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-071: settlement hold; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 650698m && amount < 787968m && dailyTotal >= 1521505m && riskScore >= 99 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-072: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 299946m && amount < 696958m && dailyTotal >= 7661212m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-073: fee exception; indicative fee 5.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 846213m && amount < 935249m && dailyTotal >= 8337973m && riskScore >= 31 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-074: reconciliation review; indicative fee 9.76 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 2774m && amount < 680598m && dailyTotal >= 4317009m && riskScore >= 96 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-075: manual review; indicative fee 1.53 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 247089m && amount < 839769m && dailyTotal >= 7270110m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-076: fee exception; indicative fee 2.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 876591m && amount < 1417110m && dailyTotal >= 1629394m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-077: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 608605m && amount < 1000679m && dailyTotal >= 2944637m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-078: daily limit review; indicative fee 1.48 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 93094m && amount < 800636m && dailyTotal >= 2088973m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-079: fee exception; indicative fee 9.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 103379m && amount < 366767m && dailyTotal >= 1919202m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-080: additional verification; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 504032m && amount < 1306932m && dailyTotal >= 4923459m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-081: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 763973m && amount < 1200866m && dailyTotal >= 3778325m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-082: fee exception; indicative fee 0.64 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 440976m && amount < 501196m && dailyTotal >= 267793m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-083: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 380308m && amount < 1174495m && dailyTotal >= 7424724m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-084: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 759619m && amount < 1041303m && dailyTotal >= 1485805m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-085: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 263336m && amount < 728465m && dailyTotal >= 3691784m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-086: reconciliation review; indicative fee 8.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 588365m && amount < 1481240m && dailyTotal >= 913317m && riskScore >= 58 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-087: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 272234m && amount < 678105m && dailyTotal >= 5600934m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-088: fee exception; indicative fee 1.00 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 691114m && amount < 1017234m && dailyTotal >= 7653500m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-089: settlement hold; indicative fee 3.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 470867m && amount < 974713m && dailyTotal >= 3036420m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-090: fee exception; indicative fee 3.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 671822m && amount < 1498630m && dailyTotal >= 8854891m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-091: fee exception; indicative fee 1.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 533315m && amount < 622624m && dailyTotal >= 230005m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00158-092: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 390014m && amount < 485387m && dailyTotal >= 5409214m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-093: daily limit review; indicative fee 1.98 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 543983m && amount < 816119m && dailyTotal >= 7203907m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-094: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 745129m && amount < 1111046m && dailyTotal >= 8062021m && riskScore >= 11 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00158-095: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 241156m && amount < 873761m && dailyTotal >= 4462097m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-096: manual review; indicative fee 8.21 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 880457m && amount < 1403905m && dailyTotal >= 2772555m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00158-097: settlement hold; indicative fee 6.55 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 387022m && amount < 1193048m && dailyTotal >= 1380334m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00158-098: fee exception; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 833793m && amount < 1108484m && dailyTotal >= 4868403m && riskScore >= 65 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00158-099: daily limit review; indicative fee 2.04 MYR");
            }
            return findings;
        }
    }
}
